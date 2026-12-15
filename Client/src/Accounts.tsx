import { Button, Form, Input, message, Modal, Select, Space, Switch, Table, Tag } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import { api } from './api'

type Assign = { roleId: number; departmentId?: number | null }
type User = { id: number; userName: string; email: string | null; isActive: boolean; roles: Assign[] }
type Role = { id: number; code: string; name: string; permissionIds: number[] }
type Perm = { id: number; code: string; name: string }
type Option = { label: string; value: number }

export function useRun() {
  const [toast, holder] = message.useMessage()
  const run = useCallback(async (task: () => Promise<void>) => {
    try { await task() } catch (e) { toast.error((e as Error).message) }
  }, [toast])
  return { run, holder, toast }
}

export function Accounts() {
  const { run, holder } = useRun()
  const [data, setData] = useState({ items: [] as User[], total: 0 })
  const [page, setPage] = useState(1)
  const [roles, setRoles] = useState<Role[]>([])
  const [units, setUnits] = useState<Option[]>([])
  const [editing, setEditing] = useState<User | 'new' | null>(null)
  const [resetting, setResetting] = useState<User | null>(null)
  const [form] = Form.useForm()
  const [resetForm] = Form.useForm()

  const load = useCallback(() => run(async () => setData(await api(`/users?page=${page}&pageSize=10`))), [page, run])
  useEffect(() => { void load() }, [load])
  useEffect(() => {
    void run(async () => {
      setRoles(await api('/roles'))
      const d = await api<{ items: { id: number; code: string; name: string }[] }>('/departments?pageSize=100')
      setUnits(d.items.map((x) => ({ value: x.id, label: `${x.code} – ${x.name}` })))
    })
  }, [run])

  const roleName = (id: number) => roles.find((r) => r.id === id)?.name ?? id
  const unitCode = (id?: number | null) => units.find((u) => u.value === id)?.label.split(' – ')[0]
  const open = (u: User | 'new') => {
    form.resetFields()
    form.setFieldsValue(u === 'new' ? { roles: [{}] } : { ...u, email: u.email ?? '' })
    setEditing(u)
  }
  const save = (v: { userName: string; email?: string; password: string; isActive: boolean; roles: Assign[] }) => run(async () => {
    const assignments = v.roles.map((r) => ({ roleId: r.roleId, departmentId: r.departmentId ?? null }))
    const email = v.email?.trim() || null
    if (editing === 'new') await api('/users', 'POST', { userName: v.userName, email, password: v.password, roles: assignments })
    else await api(`/users/${(editing as User).id}`, 'PUT', { email, isActive: v.isActive, roles: assignments })
    setEditing(null)
    await load()
  })

  return (
    <>
      {holder}
      <Button type="primary" className="mb-4" onClick={() => open('new')}>Thêm tài khoản</Button>
      <Table<User> rowKey="id" dataSource={data.items} scroll={{ x: true }}
        pagination={{ current: page, pageSize: 10, total: data.total, onChange: setPage }}
        columns={[
          { title: 'Tên đăng nhập', dataIndex: 'userName' },
          { title: 'Email', dataIndex: 'email' },
          { title: 'Trạng thái', dataIndex: 'isActive', render: (v: boolean) => <Tag color={v ? 'green' : 'default'}>{v ? 'Hoạt động' : 'Đã khóa'}</Tag> },
          { title: 'Vai trò', render: (_, u) => u.roles.map((r, i) => <Tag key={i}>{roleName(r.roleId)}{r.departmentId ? ` · ${unitCode(r.departmentId)}` : ''}</Tag>) },
          { title: '', width: 220, render: (_, u) => (
            <>
              <Button type="link" onClick={() => open(u)}>Sửa</Button>
              <Button type="link" onClick={() => { resetForm.resetFields(); setResetting(u) }}>Đặt lại mật khẩu</Button>
            </>
          ) },
        ]} />

      <Modal open={editing !== null} title={editing === 'new' ? 'Thêm tài khoản' : 'Sửa tài khoản'} okText="Lưu" cancelText="Hủy"
        onOk={() => form.submit()} onCancel={() => setEditing(null)} forceRender>
        <Form form={form} layout="vertical" onFinish={save} requiredMark={false}>
          <Form.Item name="userName" label="Tên đăng nhập" rules={[{ required: true, pattern: /^[A-Za-z0-9._-]+$/, message: 'Chỉ dùng chữ không dấu, số, . _ -' }]}>
            <Input disabled={editing !== 'new'} maxLength={50} />
          </Form.Item>
          <Form.Item name="email" label="Email" rules={[{ type: 'email', message: 'Email không hợp lệ' }]}><Input maxLength={254} /></Form.Item>
          {editing === 'new'
            ? <Form.Item name="password" label="Mật khẩu (tối thiểu 8 ký tự)" rules={[{ required: true, min: 8, message: 'Tối thiểu 8 ký tự' }]}><Input.Password autoComplete="new-password" /></Form.Item>
            : <Form.Item name="isActive" label="Đang hoạt động" valuePropName="checked"><Switch /></Form.Item>}
          <Form.List name="roles">
            {(fields, { add, remove }) => (
              <>
                {fields.map((f) => (
                  <Space key={f.key} align="start" className="flex">
                    <Form.Item name={[f.name, 'roleId']} rules={[{ required: true, message: 'Chọn vai trò' }]}>
                      <Select placeholder="Vai trò" className="w-44" options={roles.map((r) => ({ value: r.id, label: r.name }))} />
                    </Form.Item>
                    <Form.Item name={[f.name, 'departmentId']}>
                      <Select placeholder="Toàn trường" allowClear showSearch optionFilterProp="label" className="w-56" options={units} />
                    </Form.Item>
                    <Button type="link" danger onClick={() => remove(f.name)}>Bỏ</Button>
                  </Space>
                ))}
                <Button onClick={() => add({})}>Thêm vai trò</Button>
              </>
            )}
          </Form.List>
        </Form>
      </Modal>

      <Modal open={resetting !== null} title={`Đặt lại mật khẩu: ${resetting?.userName}`} okText="Đặt lại" cancelText="Hủy"
        onOk={() => resetForm.submit()} onCancel={() => setResetting(null)} forceRender>
        <Form form={resetForm} layout="vertical" requiredMark={false}
          onFinish={(v) => run(async () => { await api(`/users/${resetting!.id}/reset-password`, 'POST', v); setResetting(null) })}>
          <Form.Item name="password" label="Mật khẩu mới (tối thiểu 8 ký tự)" rules={[{ required: true, min: 8, message: 'Tối thiểu 8 ký tự' }]}>
            <Input.Password autoComplete="new-password" />
          </Form.Item>
        </Form>
      </Modal>
    </>
  )
}

export function Roles() {
  const { run, holder } = useRun()
  const [roles, setRoles] = useState<Role[]>([])
  const [perms, setPerms] = useState<Perm[]>([])
  const [editing, setEditing] = useState<Role | null>(null)
  const [ids, setIds] = useState<number[]>([])

  const load = useCallback(() => run(async () => {
    setRoles(await api('/roles'))
    setPerms(await api('/permissions'))
  }), [run])
  useEffect(() => { void load() }, [load])

  return (
    <>
      {holder}
      <Table<Role> rowKey="id" dataSource={roles} pagination={false} scroll={{ x: true }}
        columns={[
          { title: 'Vai trò', dataIndex: 'name' },
          { title: 'Mã', dataIndex: 'code' },
          { title: 'Quyền', render: (_, r) => r.permissionIds.map((id) => <Tag key={id}>{perms.find((p) => p.id === id)?.name ?? id}</Tag>) },
          { title: '', width: 90, render: (_, r) => (
            <Button type="link" disabled={r.code === 'Admin'} onClick={() => { setIds(r.permissionIds); setEditing(r) }}>Sửa quyền</Button>
          ) },
        ]} />
      <Modal open={editing !== null} title={`Quyền của vai trò: ${editing?.name}`} okText="Lưu" cancelText="Hủy" onCancel={() => setEditing(null)}
        onOk={() => run(async () => { await api(`/roles/${editing!.id}/permissions`, 'PUT', { permissionIds: ids }); setEditing(null); await load() })}>
        <Select mode="multiple" className="w-full" value={ids} onChange={setIds} options={perms.map((p) => ({ value: p.id, label: p.name }))} />
        <p className="mt-3 text-sm text-gray-500">Quyền mới có hiệu lực với người dùng sau khi họ đăng nhập lại hoặc làm mới phiên (tối đa 15 phút).</p>
      </Modal>
    </>
  )
}
