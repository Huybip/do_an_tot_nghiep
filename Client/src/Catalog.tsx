import { Button, Form, Input, message, Modal, Popconfirm, Select, Table } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import { api } from './api'

type Row = Record<string, string | number | null>
type Option = { label: string; value: number }
type Field = { name: string; label: string; kind?: 'select' | 'date' | 'number'; options?: Option[]; optional?: boolean }
type Config = { path: string; label: string; fields: Field[]; lookups?: Record<string, string> }

const TYPES = ['Trường', 'Khoa', 'Viện', 'Bộ môn'].map((label, i) => ({ label, value: i + 1 }))
const CODE_NAME: Field[] = [{ name: 'code', label: 'Mã' }, { name: 'name', label: 'Tên' }]

export const CATALOGS: Config[] = [
  { path: 'departments', label: 'Đơn vị đào tạo', fields: [...CODE_NAME, { name: 'type', label: 'Loại đơn vị', kind: 'select', options: TYPES }] },
  { path: 'majors', label: 'Ngành', lookups: { departmentId: 'departments', parentMajorId: 'majors' }, fields: [...CODE_NAME,
    { name: 'departmentId', label: 'Đơn vị quản lý', kind: 'select' },
    { name: 'parentMajorId', label: 'Thuộc ngành (nếu là chuyên ngành)', kind: 'select', optional: true }] },
  { path: 'education-levels', label: 'Trình độ', fields: CODE_NAME },
  { path: 'training-types', label: 'Loại hình', fields: CODE_NAME },
  { path: 'delivery-modes', label: 'Phương thức', fields: CODE_NAME },
  { path: 'semesters', label: 'Học kỳ', fields: [...CODE_NAME, { name: 'academicYear', label: 'Năm học (VD 2026-2027)' },
    { name: 'startDate', label: 'Bắt đầu', kind: 'date' }, { name: 'endDate', label: 'Kết thúc', kind: 'date' }] },
  { path: 'room-types', label: 'Loại phòng', fields: CODE_NAME },
  { path: 'classes', label: 'Lớp hành chính', lookups: { majorId: 'majors', cohortId: 'cohorts' }, fields: [...CODE_NAME,
    { name: 'majorId', label: 'Ngành', kind: 'select' }, { name: 'cohortId', label: 'Khóa tuyển sinh', kind: 'select' }] },
  { path: 'cohorts', label: 'Khóa tuyển sinh', fields: [...CODE_NAME, { name: 'admissionYear', label: 'Năm tuyển sinh', kind: 'number' }] },
]

export default function Catalog({ config }: { config: Config }) {
  const { path, fields, lookups } = config
  const [data, setData] = useState({ items: [] as Row[], total: 0 })
  const [page, setPage] = useState(1)
  const [options, setOptions] = useState<Record<string, Option[]>>({})
  const [editing, setEditing] = useState<Row | 'new' | null>(null)
  const [form] = Form.useForm()
  const [toast, holder] = message.useMessage()

  const run = useCallback(async (task: () => Promise<void>) => {
    try { await task() } catch (e) { toast.error((e as Error).message) }
  }, [toast])
  const load = useCallback(() => run(async () => setData(await api(`/${path}?page=${page}&pageSize=10`))), [path, page, run])
  const loadOptions = useCallback(() => run(async () => {
    const entries = await Promise.all(Object.entries(lookups ?? {}).map(async ([field, source]) => {
      const list = await api<{ items: Row[] }>(`/${source}?pageSize=100`)
      return [field, list.items.map((x) => ({ value: x.id as number, label: `${x.code} – ${x.name}` }))] as const
    }))
    setOptions(Object.fromEntries(entries))
  }), [lookups, run])
  useEffect(() => { void load() }, [load])
  useEffect(() => { void loadOptions() }, [loadOptions])

  const open = (row: Row | 'new') => { form.resetFields(); form.setFieldsValue(row === 'new' ? {} : row); setEditing(row) }
  const label = (field: string, id: unknown) => options[field]?.find((o) => o.value === id)?.label ?? ''
  const save = (values: Row) => run(async () => {
    const body: Row = { ...(editing === 'new' ? {} : editing), ...values, parentMajorId: values.parentMajorId ?? null }
    for (const f of fields) if (f.kind === 'number') body[f.name] = Number(body[f.name])
    if (editing === 'new') await api(`/${path}`, 'POST', body)
    else await api(`/${path}/${(editing as Row).id}`, 'PUT', body)
    setEditing(null)
    await Promise.all([load(), loadOptions()])
  })

  return (
    <>
      {holder}
      <Button type="primary" className="mb-4" onClick={() => open('new')}>Thêm</Button>
      <Table<Row> rowKey="id" dataSource={data.items} scroll={{ x: true }}
        pagination={{ current: page, pageSize: 10, total: data.total, onChange: setPage }}
        locale={{ emptyText: 'Chưa có dữ liệu. Chọn Thêm để tạo mục đầu tiên.' }}
        columns={[
          ...fields.map((f) => ({
            title: f.label.replace(/ \(.*\)$/, ''), dataIndex: f.name,
            render: (v: unknown) => (f.name === 'type' ? TYPES[(v as number) - 1]?.label : f.options || lookups?.[f.name] ? label(f.name, v) : (v as string)),
          })),
          {
            title: '', width: 130,
            render: (_: unknown, r: Row) => (
              <>
                <Button type="link" onClick={() => open(r)}>Sửa</Button>
                <Popconfirm title={`Xóa ${r.code}?`} okText="Xóa" cancelText="Hủy"
                  onConfirm={() => run(async () => { await api(`/${path}/${r.id}`, 'DELETE'); await load(); await loadOptions() })}>
                  <Button type="link" danger>Xóa</Button>
                </Popconfirm>
              </>
            ),
          },
        ]} />
      <Modal open={editing !== null} title={editing === 'new' ? 'Thêm mới' : 'Sửa'} okText="Lưu" cancelText="Hủy"
        onOk={() => form.submit()} onCancel={() => setEditing(null)} destroyOnHidden forceRender>
        <Form form={form} layout="vertical" onFinish={save} requiredMark={false}>
          {fields.map((f) => (
            <Form.Item key={f.name} name={f.name} label={f.label} rules={[{ required: !f.optional, message: 'Không được để trống' }]}>
              {f.kind === 'select'
                ? <Select allowClear={f.optional} showSearch optionFilterProp="label" options={f.options ?? options[f.name]?.filter((o) => o.value !== (editing as Row)?.id || f.name !== 'parentMajorId')} />
                : <Input type={f.kind === 'date' || f.kind === 'number' ? f.kind : 'text'} maxLength={f.name === 'code' ? 20 : 200} />}
            </Form.Item>
          ))}
        </Form>
      </Modal>
    </>
  )
}
