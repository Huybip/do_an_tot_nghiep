import { Alert, Button, Form, Input, InputNumber, Modal, Popconfirm, Select, Space, Table, Tag } from 'antd'
import { useCallback, useEffect, useState } from 'react'
import { useLookup } from './Academic'
import { useRun } from './Accounts'
import { api, can } from './api'
import { RemoteSelect } from './RemoteSelect'

type Period = { periodNo: number; startTime: string; endTime: string }
type Timetable = { id: number; semesterId: number; version: number; status: number; note: string | null; approvedAt: string | null; publishedAt: string | null; entryCount: number }
type Entry = {
  id: number; sectionId: number; sectionCode: string; courseCode: string; courseName: string; lecturerId: number | null; lecturerName: string | null
  roomId: number; roomCode: string; dayOfWeek: number; startPeriod: number; periodCount: number; startWeek: number; endWeek: number
}
type Conflict = { kind: number; severity: number; message: string }
type Detail = { timetable: Timetable; totalWeeks: number; entries: Entry[]; conflicts: Conflict[] }
type History = { at: string; userName: string | null; action: string; detail: string | null }

const DAYS = ['T2', 'T3', 'T4', 'T5', 'T6', 'T7', 'CN']
const DAY_NAMES = ['Thứ Hai', 'Thứ Ba', 'Thứ Tư', 'Thứ Năm', 'Thứ Sáu', 'Thứ Bảy', 'Chủ Nhật']
const STATUS = [
  { value: 1, label: 'Nháp', color: 'default' }, { value: 2, label: 'Đã duyệt', color: 'blue' },
  { value: 3, label: 'Đã công bố', color: 'green' }, { value: 4, label: 'Đã lưu trữ', color: 'default' },
]
const hhmm = (t: string) => t.slice(0, 5)
const minutes = (t: string) => Number(t.slice(0, 2)) * 60 + Number(t.slice(3, 5))
const clock = (m: number) => `${String(Math.floor(m / 60)).padStart(2, '0')}:${String(m % 60).padStart(2, '0')}`
const CALENDAR_START = 5 * 60
const SLOT_MINUTES = 30
const GRID_STEP_MINUTES = 5
const GRID_STEP_HEIGHT = 5
type Semester = { id: number; startDate: string; endDate: string }

function localDate(value: string) {
  const [year, month, day] = value.slice(0, 10).split('-').map(Number)
  return new Date(year, month - 1, day)
}

function addDays(date: Date, days: number) {
  const result = new Date(date)
  result.setDate(result.getDate() + days)
  return result
}

function mondayOf(date: Date) {
  return addDays(date, -(date.getDay() === 0 ? 6 : date.getDay() - 1))
}

function displayDate(date: Date) {
  return date.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })
}

function weekStartDate(startDate: string | undefined, week: number) {
  const start = startDate ? mondayOf(localDate(startDate)) : mondayOf(new Date())
  return addDays(start, (week - 1) * 7)
}

function currentSemesterWeek(startDate: string | undefined, totalWeeks: number) {
  if (!startDate) return 1
  const firstWeek = mondayOf(localDate(startDate)).getTime()
  const today = mondayOf(new Date()).getTime()
  return Math.min(totalWeeks, Math.max(1, Math.floor((today - firstWeek) / (7 * 24 * 60 * 60 * 1000)) + 1))
}

export function Periods() {
  const { run, holder } = useRun()
  const [form] = Form.useForm<{ periods: { startTime: string; endTime: string }[] }>()
  const [quick, setQuick] = useState(false)
  const [quickForm] = Form.useForm()
  const writable = can('timetable.write')

  const load = useCallback(() => run(async () => {
    const list = await api<Period[]>('/periods')
    form.setFieldsValue({ periods: list.map((p) => ({ startTime: hhmm(p.startTime), endTime: hhmm(p.endTime) })) })
  }), [form, run])
  useEffect(() => { void load() }, [load])

  const save = (v: { periods?: { startTime: string; endTime: string }[] }) => run(async () => {
    const items = (v.periods ?? []).map((p, i) => ({ periodNo: i + 1, startTime: `${p.startTime}:00`, endTime: `${p.endTime}:00` }))
    await api('/periods', 'PUT', items)
    await load()
  })
  const generate = (v: { first: string; lesson: number; gap: number; count: number }) => {
    const start = minutes(v.first)
    form.setFieldsValue({ periods: Array.from({ length: v.count }, (_, i) => ({ startTime: clock(start + i * (v.lesson + v.gap)), endTime: clock(start + i * (v.lesson + v.gap) + v.lesson) })) })
    setQuick(false)
  }

  return (
    <>
      {holder}
      <p className="mt-0 max-w-xl text-gray-600">Mỗi tiết có giờ bắt đầu và kết thúc. Thời khóa biểu xếp lịch theo số tiết này.</p>
      <Form form={form} onFinish={save} layout="vertical" disabled={!writable}>
        <Form.List name="periods">
          {(fields, { add, remove }) => (
            <>
              {fields.map((f, i) => (
                <Space key={f.key} align="baseline" className="flex">
                  <span className="inline-block w-16">Tiết {i + 1}</span>
                  <Form.Item name={[f.name, 'startTime']} rules={[{ required: true, message: 'Chọn giờ' }]}><Input type="time" /></Form.Item>
                  <Form.Item name={[f.name, 'endTime']} rules={[{ required: true, message: 'Chọn giờ' }]}><Input type="time" /></Form.Item>
                  {i === fields.length - 1 && <Button type="link" danger onClick={() => remove(f.name)}>Bỏ tiết cuối</Button>}
                </Space>
              ))}
              <Space className="mt-2">
                <Button onClick={() => add({ startTime: '', endTime: '' })}>Thêm tiết</Button>
                <Button onClick={() => { quickForm.setFieldsValue({ first: '07:00', lesson: 45, gap: 5, count: 10 }); setQuick(true) }}>Tạo nhanh</Button>
                {writable && <Button type="primary" htmlType="submit">Lưu khung giờ</Button>}
              </Space>
            </>
          )}
        </Form.List>
      </Form>
      <Modal open={quick} title="Tạo nhanh khung giờ" okText="Tạo" cancelText="Hủy" onOk={() => quickForm.submit()} onCancel={() => setQuick(false)} forceRender>
        <Form form={quickForm} layout="vertical" onFinish={generate} requiredMark={false}>
          <Form.Item name="first" label="Giờ bắt đầu tiết 1" rules={[{ required: true }]}><Input type="time" /></Form.Item>
          <Space>
            <Form.Item name="lesson" label="Phút mỗi tiết" rules={[{ required: true }]}><InputNumber min={10} max={180} /></Form.Item>
            <Form.Item name="gap" label="Phút nghỉ giữa tiết" rules={[{ required: true }]}><InputNumber min={0} max={60} /></Form.Item>
            <Form.Item name="count" label="Số tiết" rules={[{ required: true }]}><InputNumber min={1} max={20} /></Form.Item>
          </Space>
        </Form>
        <p className="text-sm text-gray-500">Kết quả chỉ điền vào form, bạn xem lại rồi bấm Lưu khung giờ.</p>
      </Modal>
    </>
  )
}

function WeekGrid({ entries, periods, week, semesterStartDate }: { entries: Entry[]; periods: Period[]; week: number; semesterStartDate?: string }) {
  const visible = entries.filter((e) => e.startWeek <= week && week <= e.endWeek)
  const periodWindows = visible.map((entry) => {
    const first = periods[entry.startPeriod - 1]
    const last = periods[entry.startPeriod + entry.periodCount - 2]
    const start = first ? minutes(first.startTime) : CALENDAR_START
    const end = last ? minutes(last.endTime) : start + entry.periodCount * SLOT_MINUTES
    return { entry, start, end }
  })
  const periodEnd = periods.length > 0 ? Math.max(...periods.map((period) => minutes(period.endTime))) : 15 * 60
  const eventEnd = periodWindows.length > 0 ? Math.max(...periodWindows.map((item) => item.end)) : 0
  const calendarEnd = Math.max(15 * 60, Math.ceil(Math.max(periodEnd, eventEnd) / SLOT_MINUTES) * SLOT_MINUTES)
  const gridSteps = Math.max(1, Math.ceil((calendarEnd - CALENDAR_START) / GRID_STEP_MINUTES))
  const startOfWeek = weekStartDate(semesterStartDate, week)
  const gridTimes = Array.from({ length: gridSteps }, (_, index) => CALENDAR_START + index * GRID_STEP_MINUTES)
  const timeLabels = gridTimes.filter((time) => time % SLOT_MINUTES === 0)

  return (
    <div className="overflow-auto rounded-lg border border-gray-200" style={{ maxHeight: 650 }}>
      <div className="min-w-[950px]">
        <div className="sticky top-0 z-20 grid" style={{ gridTemplateColumns: '72px repeat(7, minmax(122px, 1fr))' }}>
          <div className="bg-[#10265f] px-2 py-2 text-center text-xs font-semibold text-white">Giờ</div>
          {DAYS.map((day, index) => (
            <div key={day} className="border-l border-white/20 bg-[#10265f] px-1 py-2 text-center text-white">
              <div className="text-xs font-semibold sm:text-sm">{DAY_NAMES[index]}</div>
              <div className="mt-0.5 text-[10px] font-medium text-white/90">{displayDate(addDays(startOfWeek, index))}</div>
            </div>
          ))}
        </div>

        <div className="grid" style={{ gridTemplateColumns: '72px repeat(7, minmax(122px, 1fr))' }}>
          <div className="relative bg-white" style={{ height: gridSteps * GRID_STEP_HEIGHT }}>
            {timeLabels.map((time) => <span key={time} className={`absolute right-2 text-xs text-[#173b70] ${time === CALENDAR_START ? 'translate-y-0' : '-translate-y-1/2'}`} style={{ top: (time - CALENDAR_START) / GRID_STEP_MINUTES * GRID_STEP_HEIGHT }}>{clock(time)}</span>)}
          </div>
          {DAYS.map((_, dayIndex) => (
            <div key={dayIndex} className="relative border-l border-gray-200 bg-white" style={{ height: gridSteps * GRID_STEP_HEIGHT }}>
              {gridTimes.map((time) => <div key={time} style={{ height: GRID_STEP_HEIGHT }} className={time % SLOT_MINUTES === 0 ? 'border-b border-gray-200' : time % 15 === 0 ? 'border-b border-dashed border-gray-100' : ''} />)}
              {periodWindows.filter(({ entry }) => entry.dayOfWeek === dayIndex + 1).map(({ entry, start, end }) => (
                <div key={entry.id} className="absolute inset-x-1 overflow-hidden rounded border border-[#0066cc] bg-[#e4f4fc] px-2 py-1 text-xs leading-[18px] text-[#064b7a] shadow-sm"
                  style={{ top: Math.max(0, (start - CALENDAR_START) / GRID_STEP_MINUTES * GRID_STEP_HEIGHT), height: Math.max(GRID_STEP_HEIGHT * 6 - 2, (end - start) / GRID_STEP_MINUTES * GRID_STEP_HEIGHT - 2) }}>
                  <strong className="block truncate font-semibold text-[#064b7a]">{entry.courseName}</strong>
                  <span className="block">{clock(start)} – {clock(end)}</span>
                  <span className="block">Tiết {entry.startPeriod} → Tiết {entry.startPeriod + entry.periodCount - 1}</span>
                  <span className="block truncate">{entry.sectionCode} · {entry.roomCode}</span>
                </div>
              ))}
            </div>
          ))}
        </div>
      </div>
    </div>
  )
}

export function Timetables() {
  const { run, holder, toast } = useRun()
  const [semesters] = useLookup('semesters', run)
  const [semesterId, setSemesterId] = useState<number>()
  const [list, setList] = useState<Timetable[]>([])
  const [periods, setPeriods] = useState<Period[]>([])
  const [detail, setDetail] = useState<Detail>()
  const [week, setWeek] = useState(1)
  const [filter, setFilter] = useState<{ lecturerId?: number; roomId?: number; sectionId?: number }>({})
  const [creating, setCreating] = useState(false)
  const [editing, setEditing] = useState<Entry | 'new' | null>(null)
  const [history, setHistory] = useState<History[] | null>(null)
  const [semester, setSemester] = useState<Semester>()
  const [form] = Form.useForm()
  const [createForm] = Form.useForm()
  const canWrite = can('timetable.write')
  const canApprove = can('timetable.approve')

  const loadList = useCallback(() => run(async () => setList(semesterId ? await api(`/timetables?semesterId=${semesterId}`) : [])), [semesterId, run])
  useEffect(() => { void loadList() }, [loadList])
  useEffect(() => { void run(async () => setPeriods(await api('/periods'))) }, [run])

  const tt = detail?.timetable
  const open = (id: number) => run(async () => { setDetail(await api(`/timetables/${id}`)); setWeek(1); setFilter({}) })
  useEffect(() => {
    if (!tt) { setSemester(undefined); return }
    void run(async () => {
      const currentSemester = await api<Semester>(`/semesters/${tt.semesterId}`)
      setSemester(currentSemester)
      setWeek(currentSemesterWeek(currentSemester.startDate, detail?.totalWeeks ?? 1))
    })
  }, [detail?.totalWeeks, run, tt?.semesterId])
  const reload = () => (detail ? open(detail.timetable.id) : Promise.resolve())
  const act = (path: string, method = 'POST') => run(async () => { await api(path, method); await Promise.all([loadList(), reload()]) })
  const draft = tt?.status === 1

  const visible = (detail?.entries ?? []).filter((e) => (!filter.lecturerId || e.lecturerId === filter.lecturerId)
    && (!filter.roomId || e.roomId === filter.roomId) && (!filter.sectionId || e.sectionId === filter.sectionId))
  const errors = (detail?.conflicts ?? []).filter((c) => c.severity === 1)
  const warnings = (detail?.conflicts ?? []).filter((c) => c.severity === 2)

  const saveEntry = (v: Record<string, number>) => run(async () => {
    const result = editing === 'new'
      ? await api<{ conflicts: Conflict[] }>(`/timetables/${tt!.id}/entries`, 'POST', v)
      : await api<{ conflicts: Conflict[] }>(`/timetables/${tt!.id}/entries/${(editing as Entry).id}`, 'PUT', v)
    setEditing(null)
    if (result.conflicts.length > 0) toast.warning(`Dòng lịch này đang có ${result.conflicts.length} xung đột hoặc cảnh báo.`)
    await Promise.all([reload(), loadList()])
  })

  if (detail && tt) {
    return (
      <>
        {holder}
        <Space className="mb-4 flex flex-wrap">
          <Button onClick={() => { setDetail(undefined); void loadList() }}>Quay lại danh sách</Button>
          <strong>Phiên bản {tt.version}</strong>
          <Tag color={STATUS[tt.status - 1].color}>{STATUS[tt.status - 1].label}</Tag>
          {draft && canApprove && <Popconfirm title="Duyệt phiên bản này?" okText="Duyệt" cancelText="Hủy" onConfirm={() => act(`/timetables/${tt.id}/approve`)}><Button type="primary">Duyệt</Button></Popconfirm>}
          {tt.status === 2 && canApprove && <Popconfirm title="Công bố cho mọi người xem? Bản đang công bố sẽ được lưu trữ." okText="Công bố" cancelText="Hủy" onConfirm={() => act(`/timetables/${tt.id}/publish`)}><Button type="primary">Công bố</Button></Popconfirm>}
          {tt.status === 2 && canApprove && <Button onClick={() => act(`/timetables/${tt.id}/reopen`)}>Mở lại để sửa</Button>}
          {canWrite && <Button onClick={() => run(async () => setHistory(await api(`/timetables/${tt.id}/history`)))}>Lịch sử thay đổi</Button>}
        </Space>

        {errors.length > 0 && <Alert type="error" showIcon className="mb-3" title={`${errors.length} lỗi cần xử lý trước khi duyệt`} description={<ul className="m-0 pl-4">{errors.map((c, i) => <li key={i}>{c.message}</li>)}</ul>} />}
        {warnings.length > 0 && <Alert type="warning" showIcon className="mb-3" title={`${warnings.length} cảnh báo`} description={<ul className="m-0 max-h-32 overflow-auto pl-4">{warnings.map((c, i) => <li key={i}>{c.message}</li>)}</ul>} />}

        <Space className="mb-4 flex flex-wrap" align="start">
          <span>Tuần</span><InputNumber min={1} max={detail.totalWeeks} value={week} onChange={(v) => setWeek(v ?? 1)} />
          <RemoteSelect path="lecturers" toOption={(l) => ({ value: l.id, label: l.fullName })} placeholder="Lọc theo giảng viên" allowClear value={filter.lecturerId} onChange={(v) => setFilter({ ...filter, lecturerId: v })} />
          <RemoteSelect path="rooms" toOption={(r) => ({ value: r.id, label: `${r.code} – ${r.name}` })} placeholder="Lọc theo phòng" allowClear value={filter.roomId} onChange={(v) => setFilter({ ...filter, roomId: v })} />
          <RemoteSelect path="course-sections" params={{ semesterId: String(tt.semesterId) }} toOption={(s) => ({ value: s.id, label: s.code })} placeholder="Lọc theo lớp" allowClear value={filter.sectionId} onChange={(v) => setFilter({ ...filter, sectionId: v })} />
          {canWrite && draft && <Button type="primary" onClick={() => { form.resetFields(); form.setFieldsValue({ dayOfWeek: 1, startPeriod: 1, periodCount: 3, startWeek: 1, endWeek: detail.totalWeeks }); setEditing('new') }}>Thêm dòng lịch</Button>}
        </Space>

        <div className="mb-4 rounded-xl border border-gray-200 bg-white p-3 sm:p-4">
          <div className="mb-3 flex flex-wrap items-center justify-between gap-3">
            <div>
              <h2 className="m-0 text-lg font-bold text-[#10265f]">Lịch của tôi</h2>
              <p className="m-0 mt-1 text-xs text-gray-500">
                {displayDate(weekStartDate(semester?.startDate, week))} – {displayDate(addDays(weekStartDate(semester?.startDate, week), 6))}
              </p>
            </div>
            <Space size="small">
              <Button aria-label="Tuần trước" onClick={() => setWeek((value) => Math.max(1, value - 1))}>←</Button>
              <Button onClick={() => setWeek(currentSemesterWeek(semester?.startDate, detail.totalWeeks))}>Tuần này</Button>
              <Button aria-label="Tuần sau" onClick={() => setWeek((value) => Math.min(detail.totalWeeks, value + 1))}>→</Button>
            </Space>
          </div>
          <WeekGrid entries={visible} periods={periods} week={week} semesterStartDate={semester?.startDate} />
        </div>

        <Table<Entry> rowKey="id" dataSource={visible} size="small" scroll={{ x: true }} pagination={{ pageSize: 15 }} locale={{ emptyText: 'Chưa có dòng lịch.' }}
          columns={[
            { title: 'Lớp', dataIndex: 'sectionCode' }, { title: 'Học phần', render: (_, e) => `${e.courseCode} – ${e.courseName}` },
            { title: 'Giảng viên', dataIndex: 'lecturerName' }, { title: 'Phòng', dataIndex: 'roomCode' },
            { title: 'Thứ', render: (_, e) => DAYS[e.dayOfWeek - 1] },
            { title: 'Tiết', render: (_, e) => `${e.startPeriod}–${e.startPeriod + e.periodCount - 1}` },
            { title: 'Tuần', render: (_, e) => `${e.startWeek}–${e.endWeek}` },
            ...(canWrite && draft ? [{ title: '', width: 130, render: (_: unknown, e: Entry) => (
              <>
                <Button type="link" onClick={() => { form.resetFields(); form.setFieldsValue(e); setEditing(e) }}>Sửa</Button>
                <Popconfirm title="Xóa dòng lịch này?" okText="Xóa" cancelText="Hủy" onConfirm={() => run(async () => { await api(`/timetables/${tt.id}/entries/${e.id}`, 'DELETE'); await Promise.all([reload(), loadList()]) })}>
                  <Button type="link" danger>Xóa</Button>
                </Popconfirm>
              </>
            ) }] : []),
          ]} />

        <Modal open={editing !== null} title={editing === 'new' ? 'Thêm dòng lịch' : 'Sửa dòng lịch'} okText="Lưu" cancelText="Hủy" onOk={() => form.submit()} onCancel={() => setEditing(null)} forceRender destroyOnHidden>
          <Form form={form} layout="vertical" onFinish={saveEntry} requiredMark={false}>
            <Form.Item name="sectionId" label="Lớp học phần" rules={[{ required: true, message: 'Chọn lớp' }]}>
              <RemoteSelect path="course-sections" params={{ semesterId: String(tt.semesterId) }} toOption={(s) => ({ value: s.id, label: `${s.code} (${s.registeredCount}/${s.maxStudents})` })}
                initial={editing && editing !== 'new' ? { value: editing.sectionId, label: editing.sectionCode } : undefined} />
            </Form.Item>
            <Form.Item name="roomId" label="Phòng" rules={[{ required: true, message: 'Chọn phòng' }]}>
              <RemoteSelect path="rooms" toOption={(r) => ({ value: r.id, label: `${r.code} – ${r.name} (${r.capacity} chỗ)` })}
                initial={editing && editing !== 'new' ? { value: editing.roomId, label: editing.roomCode } : undefined} />
            </Form.Item>
            <Space className="flex flex-wrap" align="start">
              <Form.Item name="dayOfWeek" label="Thứ" rules={[{ required: true }]}><Select className="w-24" options={DAYS.map((d, i) => ({ value: i + 1, label: d }))} /></Form.Item>
              <Form.Item name="startPeriod" label="Từ tiết" rules={[{ required: true }]}><InputNumber min={1} max={periods.length || 20} /></Form.Item>
              <Form.Item name="periodCount" label="Số tiết" rules={[{ required: true }]}><InputNumber min={1} max={15} /></Form.Item>
            </Space>
            <Space align="start">
              <Form.Item name="startWeek" label="Từ tuần" rules={[{ required: true }]}><InputNumber min={1} max={detail.totalWeeks} /></Form.Item>
              <Form.Item name="endWeek" label="Đến tuần" rules={[{ required: true }]}><InputNumber min={1} max={detail.totalWeeks} /></Form.Item>
            </Space>
          </Form>
        </Modal>
        <Modal open={history !== null} title="Lịch sử thay đổi" footer={null} onCancel={() => setHistory(null)} width={640}>
          <Table<History> rowKey={(h) => `${h.at}${h.action}${h.detail}`} dataSource={history ?? []} size="small" pagination={{ pageSize: 8 }}
            columns={[{ title: 'Lúc', render: (_, h) => new Date(h.at + 'Z').toLocaleString('vi-VN') }, { title: 'Người làm', dataIndex: 'userName' }, { title: 'Nội dung', render: (_, h) => h.detail ?? h.action }]} />
        </Modal>
      </>
    )
  }

  return (
    <>
      {holder}
      <Space className="mb-4 flex flex-wrap">
        <Select placeholder="Chọn học kỳ" showSearch optionFilterProp="label" options={semesters} className="w-72" onChange={setSemesterId} />
        {canWrite && semesterId && <Button type="primary" onClick={() => { createForm.resetFields(); setCreating(true) }}>Tạo phiên bản mới</Button>}
      </Space>
      <Table<Timetable> rowKey="id" dataSource={list} pagination={false} locale={{ emptyText: semesterId ? 'Chưa có thời khóa biểu cho học kỳ này.' : 'Chọn học kỳ để xem.' }}
        columns={[
          { title: 'Phiên bản', dataIndex: 'version' },
          { title: 'Trạng thái', render: (_, t) => <Tag color={STATUS[t.status - 1].color}>{STATUS[t.status - 1].label}</Tag> },
          { title: 'Số dòng lịch', dataIndex: 'entryCount' },
          { title: 'Ghi chú', dataIndex: 'note' },
          { title: '', width: 220, render: (_, t) => (
            <>
              <Button type="link" onClick={() => open(t.id)}>Mở</Button>
              {canWrite && <Button type="link" onClick={() => { createForm.setFieldsValue({ copyFromId: t.id }); setCreating(true) }}>Sao chép</Button>}
              {canWrite && t.status === 1 && (
                <Popconfirm title="Xóa bản nháp này?" okText="Xóa" cancelText="Hủy" onConfirm={() => act(`/timetables/${t.id}`, 'DELETE')}><Button type="link" danger>Xóa</Button></Popconfirm>
              )}
            </>
          ) },
        ]} />
      <Modal open={creating} title="Tạo phiên bản thời khóa biểu" okText="Tạo" cancelText="Hủy" onOk={() => createForm.submit()} onCancel={() => setCreating(false)} forceRender>
        <Form form={createForm} layout="vertical" requiredMark={false}
          onFinish={(v) => run(async () => { const created = await api<Timetable>('/timetables', 'POST', { ...v, semesterId, copyFromId: v.copyFromId ?? null }); setCreating(false); await loadList(); await open(created.id) })}>
          <Form.Item name="copyFromId" label="Sao chép từ (để trống để tạo bản trống)">
            <Select allowClear options={list.map((t) => ({ value: t.id, label: `Phiên bản ${t.version} (${STATUS[t.status - 1].label})` }))} />
          </Form.Item>
          <Form.Item name="note" label="Ghi chú"><Input maxLength={500} /></Form.Item>
        </Form>
      </Modal>
    </>
  )
}
