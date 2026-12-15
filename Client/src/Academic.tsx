import { Button, Form, Input, InputNumber, Modal, Popconfirm, Select, Space, Switch, Table, Tag } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import { useRun } from './Accounts'
import { api, can } from './api'

type Option = { label: string; value: number }
type Prereq = { requiredCourseId: number; type: number }
type Course = { requiredRoomTypeId?: number | null; id: number; code: string; name: string; credits: number; theoryPeriods: number; practicePeriods: number; prerequisites: Prereq[] }
type CurrCourse = { courseId: number; isRequired: boolean; electiveGroup?: string | null; suggestedTerm?: number | null }
type Curriculum = {
  id: number; majorId: number; cohortId: number; educationLevelId: number; trainingTypeId: number
  version: number; requiredCredits: number; status: number; courses: CurrCourse[]
}

const PRE_TYPES: Option[] = [{ value: 1, label: 'Tiên quyết' }, { value: 2, label: 'Học trước' }, { value: 3, label: 'Song hành' }]
const STATUS = [['', 'default'], ['Nháp', 'default'], ['Đã duyệt', 'green'], ['Ngừng', 'default']]

export function useLookup(path: string, run: ReturnType<typeof useRun>['run'], enabled = true) {
  const [options, setOptions] = useState<Option[]>([])
  const reload = useCallback(() => run(async () => {
    const list = await api<{ items: { id: number; code?: string; name?: string; lecturerCode?: string; fullName?: string }[] }>(`/${path}?pageSize=100`)
    setOptions(list.items.map((x) => {
      const code = x.code ?? x.lecturerCode ?? String(x.id)
      const name = x.name ?? x.fullName
      return { value: x.id, label: name ? `${code} – ${name}` : code }
    }))
  }), [path, run])
  useEffect(() => { if (enabled) void reload() }, [reload, enabled])
  return [options, reload] as const
}
const labelOf = (options: Option[], id: number) => options.find((o) => o.value === id)?.label ?? id
export const codeOf = (options: Option[], id: number) => String(labelOf(options, id)).split(' – ')[0]

export function Courses() {
  const { run, holder } = useRun()
  const [data, setData] = useState({ items: [] as Course[], total: 0 })
  const [page, setPage] = useState(1)
  const [all, reloadAll] = useLookup('courses', run)
  const [roomTypes] = useLookup('room-types', run)
  const [editing, setEditing] = useState<Course | 'new' | null>(null)
  const [form] = Form.useForm()
  const writable = can('curriculum.write')

  const load = useCallback(() => run(async () => setData(await api(`/courses?page=${page}&pageSize=10`))), [page, run])
  useEffect(() => { void load() }, [load])
  const refresh = () => Promise.all([load(), reloadAll()])

  const open = (c: Course | 'new') => { form.resetFields(); form.setFieldsValue(c === 'new' ? { credits: 3, theoryPeriods: 30, practicePeriods: 0, prerequisites: [] } : c); setEditing(c) }
  const save = (v: Course) => run(async () => {
    const body = { ...v, prerequisites: v.prerequisites ?? [], requiredRoomTypeId: v.requiredRoomTypeId ?? null }
    if (editing === 'new') await api('/courses', 'POST', body)
    else await api(`/courses/${(editing as Course).id}`, 'PUT', body)
    setEditing(null)
    await refresh()
  })
  const self = editing === 'new' || editing === null ? 0 : editing.id

  return (
    <>
      {holder}
      {writable && <Button type="primary" className="mb-4" onClick={() => open('new')}>Thêm học phần</Button>}
      <Table<Course> rowKey="id" dataSource={data.items} scroll={{ x: true }}
        pagination={{ current: page, pageSize: 10, total: data.total, onChange: setPage }}
        locale={{ emptyText: 'Chưa có học phần.' }}
        columns={[
          { title: 'Mã', dataIndex: 'code' },
          { title: 'Tên', dataIndex: 'name' },
          { title: 'Tín chỉ', dataIndex: 'credits' },
          { title: 'Tiết LT', dataIndex: 'theoryPeriods' },
          { title: 'Tiết TH', dataIndex: 'practicePeriods' },
          { title: 'Loại phòng', render: (_, c) => (c.requiredRoomTypeId ? codeOf(roomTypes, c.requiredRoomTypeId) : '') },
          { title: 'Điều kiện', render: (_, c) => c.prerequisites.map((p, i) => <Tag key={i}>{PRE_TYPES[p.type - 1].label}: {codeOf(all, p.requiredCourseId)}</Tag>) },
          ...(writable ? [{ title: '', width: 130, render: (_: unknown, c: Course) => (
            <>
              <Button type="link" onClick={() => open(c)}>Sửa</Button>
              <Popconfirm title={`Xóa ${c.code}?`} okText="Xóa" cancelText="Hủy"
                onConfirm={() => run(async () => { await api(`/courses/${c.id}`, 'DELETE'); await refresh() })}>
                <Button type="link" danger>Xóa</Button>
              </Popconfirm>
            </>
          ) }] : []),
        ]} />
      <Modal open={editing !== null} title={editing === 'new' ? 'Thêm học phần' : 'Sửa học phần'} okText="Lưu" cancelText="Hủy"
        onOk={() => form.submit()} onCancel={() => setEditing(null)} forceRender>
        <Form form={form} layout="vertical" onFinish={save} requiredMark={false}>
          <Form.Item name="code" label="Mã" rules={[{ required: true, message: 'Nhập mã' }]}><Input maxLength={20} /></Form.Item>
          <Form.Item name="name" label="Tên" rules={[{ required: true, message: 'Nhập tên' }]}><Input maxLength={200} /></Form.Item>
          <Space>
            <Form.Item name="credits" label="Tín chỉ" rules={[{ required: true }]}><InputNumber min={0.5} max={30} step={0.5} /></Form.Item>
            <Form.Item name="theoryPeriods" label="Tiết lý thuyết" rules={[{ required: true }]}><InputNumber min={0} max={1000} /></Form.Item>
            <Form.Item name="practicePeriods" label="Tiết thực hành" rules={[{ required: true }]}><InputNumber min={0} max={1000} /></Form.Item>
          </Space>
          <Form.Item name="requiredRoomTypeId" label="Loại phòng yêu cầu (nếu có)"><Select allowClear options={roomTypes} /></Form.Item>
          <Form.List name="prerequisites">
            {(fields, { add, remove }) => (
              <>
                {fields.map((f) => (
                  <Space key={f.key} align="start" className="flex">
                    <Form.Item name={[f.name, 'requiredCourseId']} rules={[{ required: true, message: 'Chọn học phần' }]}>
                      <Select placeholder="Học phần điều kiện" showSearch optionFilterProp="label" className="w-64" options={all.filter((o) => o.value !== self)} />
                    </Form.Item>
                    <Form.Item name={[f.name, 'type']} rules={[{ required: true, message: 'Chọn loại' }]}>
                      <Select placeholder="Loại" className="w-32" options={PRE_TYPES} />
                    </Form.Item>
                    <Button type="link" danger onClick={() => remove(f.name)}>Bỏ</Button>
                  </Space>
                ))}
                <Button onClick={() => add({})}>Thêm điều kiện</Button>
              </>
            )}
          </Form.List>
        </Form>
      </Modal>
    </>
  )
}

export function Curriculums() {
  const { run, holder } = useRun()
  const [data, setData] = useState({ items: [] as Curriculum[], total: 0 })
  const [page, setPage] = useState(1)
  const [majors] = useLookup('majors', run)
  const [cohorts] = useLookup('cohorts', run)
  const [levels] = useLookup('education-levels', run)
  const [types] = useLookup('training-types', run)
  const [courses] = useLookup('courses', run)
  const [editing, setEditing] = useState<Curriculum | 'new' | null>(null)
  const [form] = Form.useForm()
  const writable = can('curriculum.write')

  const load = useCallback(() => run(async () => setData(await api(`/curriculums?page=${page}&pageSize=10`))), [page, run])
  useEffect(() => { void load() }, [load])

  const open = (c: Curriculum | 'new') => { form.resetFields(); form.setFieldsValue(c === 'new' ? { version: 1, requiredCredits: 120, courses: [] } : c); setEditing(c) }
  const save = (v: Curriculum) => run(async () => {
    const body = { ...v, courses: (v.courses ?? []).map((c) => ({ courseId: c.courseId, isRequired: !!c.isRequired, electiveGroup: c.electiveGroup || null, suggestedTerm: c.suggestedTerm ?? null })) }
    if (editing === 'new') await api('/curriculums', 'POST', body)
    else await api(`/curriculums/${(editing as Curriculum).id}`, 'PUT', body)
    setEditing(null)
    await load()
  })
  const action = (path: string, method = 'POST') => run(async () => { await api(path, method); await load() })
  const select = (name: string, label: string, options: Option[]) => (
    <Form.Item name={name} label={label} rules={[{ required: true, message: 'Chọn' }]} className="min-w-52 flex-1">
      <Select showSearch optionFilterProp="label" options={options} />
    </Form.Item>
  )

  return (
    <>
      {holder}
      {writable && <Button type="primary" className="mb-4" onClick={() => open('new')}>Thêm chương trình</Button>}
      <Table<Curriculum> rowKey="id" dataSource={data.items} scroll={{ x: true }}
        pagination={{ current: page, pageSize: 10, total: data.total, onChange: setPage }}
        locale={{ emptyText: 'Chưa có chương trình đào tạo.' }}
        columns={[
          { title: 'Ngành', render: (_, c) => labelOf(majors, c.majorId) },
          { title: 'Khóa', render: (_, c) => codeOf(cohorts, c.cohortId) },
          { title: 'Trình độ', render: (_, c) => codeOf(levels, c.educationLevelId) },
          { title: 'Loại hình', render: (_, c) => codeOf(types, c.trainingTypeId) },
          { title: 'Phiên bản', dataIndex: 'version' },
          { title: 'Tín chỉ yêu cầu', dataIndex: 'requiredCredits' },
          { title: 'Số học phần', render: (_, c) => c.courses.length },
          { title: 'Trạng thái', render: (_, c) => <Tag color={STATUS[c.status][1]}>{STATUS[c.status][0]}</Tag> },
          ...(writable ? [{ title: '', width: 260, render: (_: unknown, c: Curriculum) => c.status === 1 ? (
            <>
              <Button type="link" onClick={() => open(c)}>Sửa</Button>
              <Popconfirm title="Sau khi duyệt sẽ không sửa được. Duyệt?" okText="Duyệt" cancelText="Hủy" onConfirm={() => action(`/curriculums/${c.id}/approve`)}>
                <Button type="link">Duyệt</Button>
              </Popconfirm>
              <Popconfirm title="Xóa chương trình nháp?" okText="Xóa" cancelText="Hủy" onConfirm={() => action(`/curriculums/${c.id}`, 'DELETE')}>
                <Button type="link" danger>Xóa</Button>
              </Popconfirm>
            </>
          ) : <Button type="link" onClick={() => action(`/curriculums/${c.id}/new-version`)}>Tạo phiên bản mới</Button> }] : []),
        ]} />
      <Modal open={editing !== null} width={820} title={editing === 'new' ? 'Thêm chương trình đào tạo' : 'Sửa chương trình đào tạo'}
        okText="Lưu" cancelText="Hủy" onOk={() => form.submit()} onCancel={() => setEditing(null)} forceRender>
        <Form form={form} layout="vertical" onFinish={save} requiredMark={false}>
          <div className="flex flex-wrap gap-x-4">
            {select('majorId', 'Ngành', majors)}
            {select('cohortId', 'Khóa tuyển sinh', cohorts)}
            {select('educationLevelId', 'Trình độ', levels)}
            {select('trainingTypeId', 'Loại hình', types)}
          </div>
          <Space>
            <Form.Item name="version" label="Phiên bản" rules={[{ required: true }]}><InputNumber min={1} max={99} /></Form.Item>
            <Form.Item name="requiredCredits" label="Tín chỉ yêu cầu" rules={[{ required: true }]}><InputNumber min={1} max={500} step={0.5} /></Form.Item>
          </Space>
          <Form.List name="courses">
            {(fields, { add, remove }) => (
              <>
                {fields.map((f) => (
                  <Space key={f.key} align="start" className="flex flex-wrap">
                    <Form.Item name={[f.name, 'courseId']} rules={[{ required: true, message: 'Chọn học phần' }]}>
                      <Select placeholder="Học phần" showSearch optionFilterProp="label" className="w-72" options={courses} />
                    </Form.Item>
                    <Form.Item name={[f.name, 'isRequired']} valuePropName="checked"><Switch checkedChildren="Bắt buộc" unCheckedChildren="Tự chọn" /></Form.Item>
                    <Form.Item name={[f.name, 'electiveGroup']}><Input placeholder="Nhóm tự chọn" maxLength={50} className="w-36" /></Form.Item>
                    <Form.Item name={[f.name, 'suggestedTerm']}><InputNumber placeholder="Kỳ" min={1} max={12} className="w-20" /></Form.Item>
                    <Button type="link" danger onClick={() => remove(f.name)}>Bỏ</Button>
                  </Space>
                ))}
                <Button onClick={() => add({ isRequired: true })}>Thêm học phần</Button>
              </>
            )}
          </Form.List>
        </Form>
      </Modal>
    </>
  )
}
