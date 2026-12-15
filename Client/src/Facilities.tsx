import { Button, Form, Input, InputNumber, Modal, Popconfirm, Select, Space, Table, Tag } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import { codeOf, useLookup } from './Academic'
import { useRun } from './Accounts'
import { api, can } from './api'

type Equipment = { name: string; quantity: number; status: number }
type Room = { id: number; code: string; name: string; building: string; roomTypeId: number; capacity: number; status: number; equipment: Equipment[] }

const STATUS = [{ value: 1, label: 'Đang dùng' }, { value: 2, label: 'Bảo trì' }, { value: 3, label: 'Ngừng sử dụng' }]
const EQUIPMENT_STATUS = [{ value: 1, label: 'Hoạt động' }, { value: 2, label: 'Hỏng' }]

export function Rooms() {
  const { run, holder } = useRun()
  const [data, setData] = useState({ items: [] as Room[], total: 0 })
  const [page, setPage] = useState(1)
  const [search, setSearch] = useState('')
  const [typeFilter, setTypeFilter] = useState<number>()
  const [statusFilter, setStatusFilter] = useState<number>()
  const [roomTypes] = useLookup('room-types', run)
  const [editing, setEditing] = useState<Room | 'new' | null>(null)
  const [form] = Form.useForm()
  const writable = can('facility.write')

  const load = useCallback(() => run(async () => {
    const q = new URLSearchParams({ page: String(page), pageSize: '10', search })
    if (typeFilter) q.set('roomTypeId', String(typeFilter))
    if (statusFilter) q.set('status', String(statusFilter))
    setData(await api(`/rooms?${q}`))
  }), [page, search, typeFilter, statusFilter, run])
  useEffect(() => { void load() }, [load])

  const open = (r: Room | 'new') => { form.resetFields(); form.setFieldsValue(r === 'new' ? { status: 1, capacity: 40, equipment: [] } : r); setEditing(r) }
  const save = (v: Room) => run(async () => {
    const body = { ...v, equipment: v.equipment ?? [] }
    if (editing === 'new') await api('/rooms', 'POST', body)
    else await api(`/rooms/${(editing as Room).id}`, 'PUT', body)
    setEditing(null)
    await load()
  })

  return (
    <>
      {holder}
      <Space className="mb-4 flex flex-wrap">
        <Input.Search placeholder="Tìm mã, tên, tòa nhà" allowClear onSearch={(v) => { setPage(1); setSearch(v) }} className="w-64" />
        <Select placeholder="Loại phòng" allowClear options={roomTypes} className="w-48" onChange={(v) => { setPage(1); setTypeFilter(v) }} />
        <Select placeholder="Tình trạng" allowClear options={STATUS} className="w-40" onChange={(v) => { setPage(1); setStatusFilter(v) }} />
        {writable && <Button type="primary" onClick={() => open('new')}>Thêm phòng</Button>}
      </Space>
      <Table<Room> rowKey="id" dataSource={data.items} scroll={{ x: true }}
        pagination={{ current: page, pageSize: 10, total: data.total, onChange: setPage }}
        locale={{ emptyText: 'Chưa có phòng học. Tạo loại phòng trước, rồi thêm phòng.' }}
        columns={[
          { title: 'Mã', dataIndex: 'code' },
          { title: 'Tên', dataIndex: 'name' },
          { title: 'Tòa nhà', dataIndex: 'building' },
          { title: 'Loại phòng', render: (_, r) => codeOf(roomTypes, r.roomTypeId) },
          { title: 'Sức chứa', dataIndex: 'capacity' },
          { title: 'Thiết bị', render: (_, r) => r.equipment.map((e) => <Tag key={e.name} color={e.status === 2 ? 'red' : undefined}>{e.name} × {e.quantity}</Tag>) },
          { title: 'Tình trạng', render: (_, r) => <Tag color={r.status === 1 ? 'green' : 'default'}>{STATUS[r.status - 1].label}</Tag> },
          ...(writable ? [{ title: '', width: 130, render: (_: unknown, r: Room) => (
            <>
              <Button type="link" onClick={() => open(r)}>Sửa</Button>
              <Popconfirm title={`Xóa ${r.code}?`} okText="Xóa" cancelText="Hủy"
                onConfirm={() => run(async () => { await api(`/rooms/${r.id}`, 'DELETE'); await load() })}>
                <Button type="link" danger>Xóa</Button>
              </Popconfirm>
            </>
          ) }] : []),
        ]} />
      <Modal open={editing !== null} title={editing === 'new' ? 'Thêm phòng học' : 'Sửa phòng học'} okText="Lưu" cancelText="Hủy"
        onOk={() => form.submit()} onCancel={() => setEditing(null)} forceRender width={640}>
        <Form form={form} layout="vertical" onFinish={save} requiredMark={false}>
          <Space className="flex flex-wrap" align="start">
            <Form.Item name="code" label="Mã phòng" rules={[{ required: true, message: 'Nhập mã' }]}><Input maxLength={20} /></Form.Item>
            <Form.Item name="name" label="Tên phòng" rules={[{ required: true, message: 'Nhập tên' }]}><Input maxLength={200} className="w-64" /></Form.Item>
          </Space>
          <Space className="flex flex-wrap" align="start">
            <Form.Item name="building" label="Tòa nhà / khu giảng đường" rules={[{ required: true, message: 'Nhập tòa nhà' }]}><Input maxLength={100} className="w-60" /></Form.Item>
            <Form.Item name="roomTypeId" label="Loại phòng" rules={[{ required: true, message: 'Chọn loại phòng' }]}><Select options={roomTypes} className="w-52" /></Form.Item>
          </Space>
          <Space className="flex flex-wrap" align="start">
            <Form.Item name="capacity" label="Sức chứa" rules={[{ required: true }]}><InputNumber min={1} max={2000} /></Form.Item>
            <Form.Item name="status" label="Tình trạng" rules={[{ required: true }]}><Select options={STATUS} className="w-44" /></Form.Item>
          </Space>
          <Form.List name="equipment">
            {(fields, { add, remove }) => (
              <>
                {fields.map((f) => (
                  <Space key={f.key} align="start" className="flex flex-wrap">
                    <Form.Item name={[f.name, 'name']} rules={[{ required: true, message: 'Nhập tên thiết bị' }]}><Input placeholder="Thiết bị" maxLength={100} className="w-56" /></Form.Item>
                    <Form.Item name={[f.name, 'quantity']} rules={[{ required: true }]}><InputNumber min={1} max={1000} placeholder="SL" /></Form.Item>
                    <Form.Item name={[f.name, 'status']} rules={[{ required: true }]}><Select options={EQUIPMENT_STATUS} className="w-32" /></Form.Item>
                    <Button type="link" danger onClick={() => remove(f.name)}>Bỏ</Button>
                  </Space>
                ))}
                <Button onClick={() => add({ quantity: 1, status: 1 })}>Thêm thiết bị</Button>
              </>
            )}
          </Form.List>
        </Form>
      </Modal>
    </>
  )
}
