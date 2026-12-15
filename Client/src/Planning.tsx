import { Button, Form, Input, InputNumber, Modal, Popconfirm, Select, Space, Table, Tag } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import { codeOf, useLookup } from './Academic'
import { useRun } from './Accounts'
import { api, can } from './api'

type Section = {
  id: number; code: string; courseId: number; semesterId: number; lecturerId: number | null; lecturerName: string | null
  maxStudents: number; registeredCount: number; status: number; cancelReason: string | null; warning: string | null
}
type Plan = { id: number; semesterId: number; courseId: number; cohortId: number; expectedStudents: number }

const STATUS = [
  { value: 1, label: 'Dự kiến', color: 'default' }, { value: 2, label: 'Đang mở đăng ký', color: 'green' },
  { value: 3, label: 'Đã đóng', color: 'orange' }, { value: 4, label: 'Đã hủy', color: 'red' },
]

export function Sections() {
  const { run, holder, toast } = useRun()
  const [data, setData] = useState({ items: [] as Section[], total: 0 })
  const [page, setPage] = useState(1)
  const [search, setSearch] = useState('')
  const [semesterFilter, setSemesterFilter] = useState<number>()
  const [statusFilter, setStatusFilter] = useState<number>()
  const [semesters] = useLookup('semesters', run)
  const [courses] = useLookup('courses', run)
  const [lecturers] = useLookup('lecturers', run, can('people.read'))
  const [editing, setEditing] = useState<Section | 'new' | null>(null)
  const [cancelling, setCancelling] = useState<Section | null>(null)
  const [reason, setReason] = useState('')
  const [form] = Form.useForm()
  const writable = can('planning.write')

  const load = useCallback(() => run(async () => {
    const q = new URLSearchParams({ page: String(page), pageSize: '10', search })
    if (semesterFilter) q.set('semesterId', String(semesterFilter))
    if (statusFilter) q.set('status', String(statusFilter))
    setData(await api(`/course-sections?${q}`))
  }), [page, search, semesterFilter, statusFilter, run])
  useEffect(() => { void load() }, [load])

  const open = (s: Section | 'new') => { form.resetFields(); form.setFieldsValue(s === 'new' ? { semesterId: semesterFilter, maxStudents: 40 } : s); setEditing(s) }
  const save = (v: Section) => run(async () => {
    const body = { ...v, lecturerId: v.lecturerId ?? null }
    const saved = editing === 'new' ? await api<Section>('/course-sections', 'POST', body) : await api<Section>(`/course-sections/${(editing as Section).id}`, 'PUT', body)
    setEditing(null)
    if (saved.warning) toast.warning(saved.warning)
    await load()
  })
  const setStatus = (s: Section, status: number, why?: string) => run(async () => {
    await api(`/course-sections/${s.id}/status`, 'POST', { status, reason: why ?? null })
    setCancelling(null)
    await load()
  })

  return (
    <>
      {holder}
      <Space className="mb-4 flex flex-wrap">
        <Select placeholder="Học kỳ" allowClear options={semesters} className="w-56" onChange={(v) => { setPage(1); setSemesterFilter(v) }} />
        <Select placeholder="Trạng thái" allowClear options={STATUS} className="w-44" onChange={(v) => { setPage(1); setStatusFilter(v) }} />
        <Input.Search placeholder="Tìm mã lớp" allowClear onSearch={(v) => { setPage(1); setSearch(v) }} className="w-48" />
        {writable && <Button type="primary" onClick={() => open('new')}>Mở lớp học phần</Button>}
      </Space>
      <Table<Section> rowKey="id" dataSource={data.items} scroll={{ x: true }}
        pagination={{ current: page, pageSize: 10, total: data.total, onChange: setPage }}
        locale={{ emptyText: 'Chưa có lớp học phần.' }}
        columns={[
          { title: 'Mã lớp', dataIndex: 'code' },
          { title: 'Học phần', render: (_, s) => codeOf(courses, s.courseId) },
          { title: 'Học kỳ', render: (_, s) => codeOf(semesters, s.semesterId) },
          { title: 'Giảng viên', dataIndex: 'lecturerName' },
          { title: 'Sĩ số', render: (_, s) => `${s.registeredCount} / ${s.maxStudents}` },
          { title: 'Trạng thái', render: (_, s) => <Tag color={STATUS[s.status - 1].color}>{STATUS[s.status - 1].label}</Tag> },
          ...(writable ? [{ title: '', width: 330, render: (_: unknown, s: Section) => s.status === 4 ? s.cancelReason : (
            <>
              <Button type="link" onClick={() => open(s)}>Sửa</Button>
              {s.status === 1 && <Button type="link" onClick={() => setStatus(s, 2)}>Mở đăng ký</Button>}
              {s.status === 2 && <Button type="link" onClick={() => setStatus(s, 3)}>Đóng</Button>}
              {s.status === 3 && <Button type="link" onClick={() => setStatus(s, 2)}>Mở lại</Button>}
              <Button type="link" danger onClick={() => { setReason(''); setCancelling(s) }}>Hủy lớp</Button>
              {s.status === 1 && (
                <Popconfirm title={`Xóa lớp ${s.code}?`} okText="Xóa" cancelText="Hủy"
                  onConfirm={() => run(async () => { await api(`/course-sections/${s.id}`, 'DELETE'); await load() })}>
                  <Button type="link" danger>Xóa</Button>
                </Popconfirm>
              )}
            </>
          ) }] : []),
        ]} />
      <Modal open={editing !== null} title={editing === 'new' ? 'Mở lớp học phần' : 'Sửa lớp học phần'} okText="Lưu" cancelText="Hủy"
        onOk={() => form.submit()} onCancel={() => setEditing(null)} forceRender>
        <Form form={form} layout="vertical" onFinish={save} requiredMark={false}>
          <Form.Item name="semesterId" label="Học kỳ" rules={[{ required: true, message: 'Chọn học kỳ' }]}><Select showSearch optionFilterProp="label" options={semesters} /></Form.Item>
          <Form.Item name="courseId" label="Học phần" rules={[{ required: true, message: 'Chọn học phần' }]}><Select showSearch optionFilterProp="label" options={courses} /></Form.Item>
          <Space className="flex flex-wrap" align="start">
            <Form.Item name="code" label="Mã lớp" rules={[{ required: true, message: 'Nhập mã lớp' }]}><Input maxLength={30} /></Form.Item>
            <Form.Item name="maxStudents" label="Sĩ số tối đa" rules={[{ required: true }]}><InputNumber min={1} max={1000} /></Form.Item>
          </Space>
          <Form.Item name="lecturerId" label="Giảng viên (có thể gán sau)">
            <Select allowClear showSearch optionFilterProp="label" options={lecturers} disabled={!can('people.read')} />
          </Form.Item>
        </Form>
      </Modal>
      <Modal open={cancelling !== null} title={`Hủy lớp ${cancelling?.code}`} okText="Hủy lớp" okButtonProps={{ danger: true }} cancelText="Đóng"
        onOk={() => cancelling && setStatus(cancelling, 4, reason)} onCancel={() => setCancelling(null)}>
        <Input.TextArea rows={3} maxLength={500} placeholder="Lý do hủy lớp" value={reason} onChange={(e) => setReason(e.target.value)} />
      </Modal>
    </>
  )
}

export function TeachingPlans() {
  const { run, holder } = useRun()
  const [data, setData] = useState({ items: [] as Plan[], total: 0 })
  const [page, setPage] = useState(1)
  const [semesterFilter, setSemesterFilter] = useState<number>()
  const [semesters] = useLookup('semesters', run)
  const [courses] = useLookup('courses', run)
  const [cohorts] = useLookup('cohorts', run)
  const [editing, setEditing] = useState<Plan | 'new' | null>(null)
  const [form] = Form.useForm()
  const writable = can('planning.write')

  const load = useCallback(() => run(async () => {
    const q = new URLSearchParams({ page: String(page), pageSize: '10' })
    if (semesterFilter) q.set('semesterId', String(semesterFilter))
    setData(await api(`/teaching-plans?${q}`))
  }), [page, semesterFilter, run])
  useEffect(() => { void load() }, [load])

  const open = (p: Plan | 'new') => { form.resetFields(); form.setFieldsValue(p === 'new' ? { semesterId: semesterFilter } : p); setEditing(p) }
  const save = (v: Plan) => run(async () => {
    if (editing === 'new') await api('/teaching-plans', 'POST', v)
    else await api(`/teaching-plans/${(editing as Plan).id}`, 'PUT', v)
    setEditing(null)
    await load()
  })

  return (
    <>
      {holder}
      <Space className="mb-4 flex flex-wrap">
        <Select placeholder="Học kỳ" allowClear options={semesters} className="w-56" onChange={(v) => { setPage(1); setSemesterFilter(v) }} />
        {writable && <Button type="primary" onClick={() => open('new')}>Thêm kế hoạch</Button>}
      </Space>
      <Table<Plan> rowKey="id" dataSource={data.items} scroll={{ x: true }}
        pagination={{ current: page, pageSize: 10, total: data.total, onChange: setPage }}
        locale={{ emptyText: 'Chưa có kế hoạch giảng dạy.' }}
        columns={[
          { title: 'Học kỳ', render: (_, p) => codeOf(semesters, p.semesterId) },
          { title: 'Học phần', render: (_, p) => String(courses.find((c) => c.value === p.courseId)?.label ?? p.courseId) },
          { title: 'Khóa', render: (_, p) => codeOf(cohorts, p.cohortId) },
          { title: 'Số người học dự kiến', dataIndex: 'expectedStudents' },
          ...(writable ? [{ title: '', width: 130, render: (_: unknown, p: Plan) => (
            <>
              <Button type="link" onClick={() => open(p)}>Sửa</Button>
              <Popconfirm title="Xóa kế hoạch này?" okText="Xóa" cancelText="Hủy"
                onConfirm={() => run(async () => { await api(`/teaching-plans/${p.id}`, 'DELETE'); await load() })}>
                <Button type="link" danger>Xóa</Button>
              </Popconfirm>
            </>
          ) }] : []),
        ]} />
      <Modal open={editing !== null} title={editing === 'new' ? 'Thêm kế hoạch giảng dạy' : 'Sửa kế hoạch giảng dạy'} okText="Lưu" cancelText="Hủy"
        onOk={() => form.submit()} onCancel={() => setEditing(null)} forceRender>
        <Form form={form} layout="vertical" onFinish={save} requiredMark={false}>
          <Form.Item name="semesterId" label="Học kỳ" rules={[{ required: true, message: 'Chọn học kỳ' }]}><Select showSearch optionFilterProp="label" options={semesters} /></Form.Item>
          <Form.Item name="courseId" label="Học phần" rules={[{ required: true, message: 'Chọn học phần' }]}><Select showSearch optionFilterProp="label" options={courses} /></Form.Item>
          <Form.Item name="cohortId" label="Khóa tuyển sinh" rules={[{ required: true, message: 'Chọn khóa' }]}><Select showSearch optionFilterProp="label" options={cohorts} /></Form.Item>
          <Form.Item name="expectedStudents" label="Số người học dự kiến" rules={[{ required: true }]}><InputNumber min={1} max={10000} /></Form.Item>
        </Form>
      </Modal>
    </>
  )
}
