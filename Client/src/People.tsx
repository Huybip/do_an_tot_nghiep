import { Button, Form, Input, Modal, Popconfirm, Select, Space, Switch, Table, Tag } from 'antd'
import { useCallback, useEffect, useMemo, useState } from 'react'
import { codeOf, useLookup } from './Academic'
import { useRun } from './Accounts'
import { api, can } from './api'

type Option = { label: string; value: number }
type Student = {
  id: number; studentCode: string; fullName: string; dateOfBirth: string; email: string | null; phone: string | null
  curriculumId: number; classId: number | null; deliveryModeId: number; status: number; userId: number | null
}
type LinkableUser = { id: number; userName: string }
type Lecturer = { id: number; lecturerCode: string; fullName: string; email: string | null; phone: string | null; departmentId: number; isActive: boolean; courseIds: number[] }
type CurriculumRow = { id: number; majorId: number; cohortId: number; version: number; status: number }

const STATUS: Option[] = [{ value: 1, label: 'Đang học' }, { value: 2, label: 'Bảo lưu' }, { value: 3, label: 'Thôi học' }, { value: 4, label: 'Đã tốt nghiệp' }]
const lookupLabel = (options: Option[], id: number | null | undefined) => (id ? options.find((o) => o.value === id)?.label ?? id : '')

export function Students() {
  const { run, holder } = useRun()
  const [data, setData] = useState({ items: [] as Student[], total: 0 })
  const [page, setPage] = useState(1)
  const [search, setSearch] = useState('')
  const [status, setStatus] = useState<number>()
  const [majors] = useLookup('majors', run)
  const [cohorts] = useLookup('cohorts', run)
  const [classes] = useLookup('classes', run)
  const [modes] = useLookup('delivery-modes', run)
  const [curricula, setCurricula] = useState<CurriculumRow[]>([])
  const [linkableUsers, setLinkableUsers] = useState<Option[]>([])
  const [editing, setEditing] = useState<Student | 'new' | null>(null)
  const [form] = Form.useForm()
  const writable = can('people.write')

  const loadLinkableUsers = useCallback((searchText: string, includeUserId?: number | null) => {
    if (!writable) return
    const q = new URLSearchParams()
    if (searchText.trim()) q.set('search', searchText.trim())
    if (includeUserId) q.set('includeUserId', String(includeUserId))
    void api<LinkableUser[]>(`/students/linkable-users?${q}`)
      .then((list) => setLinkableUsers(list.map((u) => ({ value: u.id, label: u.userName }))))
      .catch(() => {})
  }, [writable])

  const load = useCallback(() => run(async () => {
    const q = new URLSearchParams({ page: String(page), pageSize: '10', search })
    if (status) q.set('status', String(status))
    setData(await api(`/students?${q}`))
  }), [page, search, status, run])
  useEffect(() => { void load() }, [load])
  useEffect(() => { void run(async () => setCurricula((await api<{ items: CurriculumRow[] }>('/curriculums?pageSize=100')).items)) }, [run])

  const curriculumOptions = useMemo(() => (approved: boolean) => curricula.filter((c) => !approved || c.status === 2).map((c) => ({
    value: c.id, label: `${codeOf(majors, c.majorId)} · ${codeOf(cohorts, c.cohortId)} · v${c.version}`,
  })), [curricula, majors, cohorts])
  const options = curriculumOptions(false)

  const open = (s: Student | 'new') => {
    form.resetFields()
    form.setFieldsValue(s === 'new' ? { status: 1 } : s)
    setEditing(s)
    loadLinkableUsers('', s === 'new' ? null : s.userId)
  }
  const save = (v: Student) => run(async () => {
    const body = { ...v, email: v.email?.trim() || null, phone: v.phone?.trim() || null, classId: v.classId ?? null, userId: v.userId ?? null }
    if (editing === 'new') await api('/students', 'POST', body)
    else await api(`/students/${(editing as Student).id}`, 'PUT', body)
    setEditing(null)
    await load()
  })

  return (
    <>
      {holder}
      <Space className="mb-4 flex flex-wrap">
        <Input.Search placeholder="Tìm mã hoặc tên" allowClear onSearch={(v) => { setPage(1); setSearch(v) }} className="w-64" />
        <Select placeholder="Trạng thái" allowClear options={STATUS} className="w-40" onChange={(v) => { setPage(1); setStatus(v) }} />
        {writable && <Button type="primary" onClick={() => open('new')}>Thêm người học</Button>}
      </Space>
      <Table<Student> rowKey="id" dataSource={data.items} scroll={{ x: true }}
        pagination={{ current: page, pageSize: 10, total: data.total, onChange: setPage }}
        locale={{ emptyText: 'Chưa có người học.' }}
        columns={[
          { title: 'Mã', dataIndex: 'studentCode' },
          { title: 'Họ tên', dataIndex: 'fullName' },
          { title: 'Ngày sinh', dataIndex: 'dateOfBirth' },
          { title: 'Chương trình', render: (_, s) => lookupLabel(options, s.curriculumId) },
          { title: 'Lớp', render: (_, s) => String(lookupLabel(classes, s.classId)).split(' – ')[0] },
          { title: 'Phương thức', render: (_, s) => String(lookupLabel(modes, s.deliveryModeId)).split(' – ')[0] },
          { title: 'Tài khoản', render: (_, s) => s.userId ? <Tag color="blue">Đã liên kết</Tag> : <Tag>Chưa liên kết</Tag> },
          { title: 'Trạng thái', render: (_, s) => <Tag color={s.status === 1 ? 'green' : 'default'}>{STATUS[s.status - 1].label}</Tag> },
          ...(writable ? [{ title: '', width: 130, render: (_: unknown, s: Student) => (
            <>
              <Button type="link" onClick={() => open(s)}>Sửa</Button>
              <Popconfirm title={`Xóa ${s.studentCode}?`} okText="Xóa" cancelText="Hủy"
                onConfirm={() => run(async () => { await api(`/students/${s.id}`, 'DELETE'); await load() })}>
                <Button type="link" danger>Xóa</Button>
              </Popconfirm>
            </>
          ) }] : []),
        ]} />
      <Modal open={editing !== null} title={editing === 'new' ? 'Thêm người học' : 'Sửa người học'} okText="Lưu" cancelText="Hủy"
        onOk={() => form.submit()} onCancel={() => setEditing(null)} forceRender>
        <Form form={form} layout="vertical" onFinish={save} requiredMark={false}>
          <Form.Item name="studentCode" label="Mã người học" rules={[{ required: true, message: 'Nhập mã' }]}><Input maxLength={20} /></Form.Item>
          <Form.Item name="fullName" label="Họ tên" rules={[{ required: true, message: 'Nhập họ tên' }]}><Input maxLength={100} /></Form.Item>
          <Form.Item name="dateOfBirth" label="Ngày sinh" rules={[{ required: true, message: 'Chọn ngày sinh' }]}><Input type="date" /></Form.Item>
          <Space className="flex flex-wrap" align="start">
            <Form.Item name="email" label="Email" rules={[{ type: 'email', message: 'Email không hợp lệ' }]}><Input maxLength={254} className="w-60" /></Form.Item>
            <Form.Item name="phone" label="Điện thoại"><Input maxLength={20} /></Form.Item>
          </Space>
          <Form.Item name="curriculumId" label="Chương trình đào tạo (đã duyệt)" rules={[{ required: true, message: 'Chọn chương trình' }]}>
            <Select showSearch optionFilterProp="label" options={curriculumOptions(true)} />
          </Form.Item>
          <Form.Item name="classId" label="Lớp hành chính"><Select allowClear showSearch optionFilterProp="label" options={classes} /></Form.Item>
          <Form.Item name="deliveryModeId" label="Phương thức đào tạo" rules={[{ required: true, message: 'Chọn phương thức' }]}><Select options={modes} /></Form.Item>
          <Form.Item name="userId" label="Tài khoản đăng nhập (cổng người học)">
            <Select
              allowClear
              showSearch
              filterOption={false}
              placeholder="Chọn tài khoản chưa liên kết"
              onSearch={(t) => loadLinkableUsers(t, editing === 'new' ? null : editing?.userId)}
              options={linkableUsers}
            />
          </Form.Item>
          <Form.Item name="status" label="Trạng thái học tập" rules={[{ required: true }]}><Select options={STATUS} /></Form.Item>
        </Form>
      </Modal>
    </>
  )
}

export function Lecturers() {
  const { run, holder } = useRun()
  const [data, setData] = useState({ items: [] as Lecturer[], total: 0 })
  const [page, setPage] = useState(1)
  const [search, setSearch] = useState('')
  const [departments] = useLookup('departments', run)
  const [courses] = useLookup('courses', run)
  const [editing, setEditing] = useState<Lecturer | 'new' | null>(null)
  const [form] = Form.useForm()
  const writable = can('people.write')

  const load = useCallback(() => run(async () => setData(await api(`/lecturers?${new URLSearchParams({ page: String(page), pageSize: '10', search })}`))), [page, search, run])
  useEffect(() => { void load() }, [load])

  const open = (l: Lecturer | 'new') => { form.resetFields(); form.setFieldsValue(l === 'new' ? { isActive: true, courseIds: [] } : l); setEditing(l) }
  const save = (v: Lecturer) => run(async () => {
    const body = { ...v, email: v.email?.trim() || null, phone: v.phone?.trim() || null, courseIds: v.courseIds ?? [] }
    if (editing === 'new') await api('/lecturers', 'POST', body)
    else await api(`/lecturers/${(editing as Lecturer).id}`, 'PUT', body)
    setEditing(null)
    await load()
  })

  return (
    <>
      {holder}
      <Space className="mb-4 flex flex-wrap">
        <Input.Search placeholder="Tìm mã hoặc tên" allowClear onSearch={(v) => { setPage(1); setSearch(v) }} className="w-64" />
        {writable && <Button type="primary" onClick={() => open('new')}>Thêm giảng viên</Button>}
      </Space>
      <Table<Lecturer> rowKey="id" dataSource={data.items} scroll={{ x: true }}
        pagination={{ current: page, pageSize: 10, total: data.total, onChange: setPage }}
        locale={{ emptyText: 'Chưa có giảng viên.' }}
        columns={[
          { title: 'Mã', dataIndex: 'lecturerCode' },
          { title: 'Họ tên', dataIndex: 'fullName' },
          { title: 'Đơn vị', render: (_, l) => lookupLabel(departments, l.departmentId) },
          { title: 'Học phần giảng dạy', render: (_, l) => l.courseIds.map((id) => <Tag key={id}>{String(lookupLabel(courses, id)).split(' – ')[0]}</Tag>) },
          { title: 'Trạng thái', render: (_, l) => <Tag color={l.isActive ? 'green' : 'default'}>{l.isActive ? 'Đang công tác' : 'Ngừng'}</Tag> },
          ...(writable ? [{ title: '', width: 130, render: (_: unknown, l: Lecturer) => (
            <>
              <Button type="link" onClick={() => open(l)}>Sửa</Button>
              <Popconfirm title={`Xóa ${l.lecturerCode}?`} okText="Xóa" cancelText="Hủy"
                onConfirm={() => run(async () => { await api(`/lecturers/${l.id}`, 'DELETE'); await load() })}>
                <Button type="link" danger>Xóa</Button>
              </Popconfirm>
            </>
          ) }] : []),
        ]} />
      <Modal open={editing !== null} title={editing === 'new' ? 'Thêm giảng viên' : 'Sửa giảng viên'} okText="Lưu" cancelText="Hủy"
        onOk={() => form.submit()} onCancel={() => setEditing(null)} forceRender>
        <Form form={form} layout="vertical" onFinish={save} requiredMark={false}>
          <Form.Item name="lecturerCode" label="Mã giảng viên" rules={[{ required: true, message: 'Nhập mã' }]}><Input maxLength={20} /></Form.Item>
          <Form.Item name="fullName" label="Họ tên" rules={[{ required: true, message: 'Nhập họ tên' }]}><Input maxLength={100} /></Form.Item>
          <Space className="flex flex-wrap" align="start">
            <Form.Item name="email" label="Email" rules={[{ type: 'email', message: 'Email không hợp lệ' }]}><Input maxLength={254} className="w-60" /></Form.Item>
            <Form.Item name="phone" label="Điện thoại"><Input maxLength={20} /></Form.Item>
          </Space>
          <Form.Item name="departmentId" label="Đơn vị (khoa, bộ môn)" rules={[{ required: true, message: 'Chọn đơn vị' }]}>
            <Select showSearch optionFilterProp="label" options={departments} />
          </Form.Item>
          <Form.Item name="courseIds" label="Học phần có thể giảng dạy"><Select mode="multiple" optionFilterProp="label" options={courses} /></Form.Item>
          <Form.Item name="isActive" label="Đang công tác" valuePropName="checked"><Switch /></Form.Item>
        </Form>
      </Modal>
    </>
  )
}
