import {
  Alert, Button, Card, Descriptions, Empty, Form, Input, InputNumber, Modal, Popconfirm, Progress, Select, Space,
  Spin, Statistic, Switch, Table, Tabs, Tag,
} from 'antd'
import { useCallback, useEffect, useMemo, useState } from 'react'
import { codeOf, useLookup } from './Academic'
import { useRun } from './Accounts'
import { api } from './api'

type Paged<T> = { items: T[]; total: number }

type Period = {
  id: number
  semesterId: number
  trainingTypeId: number
  openAt: string
  closeAt: string
  minCredits: number | null
  maxCredits: number | null
  openSectionCount?: number
}

type OpenPeriodOption = {
  id: number
  semesterId: number
  semesterCode: string
  semesterName: string
  academicYear: string
  openAt: string
  closeAt: string
  minCredits: number | null
  maxCredits: number | null
}

type SectionDetail = {
  id: number
  code: string
  courseId: number
  courseCode: string
  courseName: string
  credits: number
  maxStudents: number
  registeredCount: number
  prerequisitesMet: boolean
  hasScheduleConflict: boolean
  blockReason: string | null
  lecturerName: string | null
  scheduleSummary: string | null
}

type MyRegistrationItem = {
  id: number
  courseSectionId: number
  sectionCode: string
  courseId: number
  courseCode: string
  courseName: string
  credits: number
  status: number
  registeredAt: string
  lecturerName: string | null
  scheduleSummary: string | null
}

type MyContext = {
  studentCode: string
  fullName: string
  trainingTypeName: string
  period: OpenPeriodOption | null
  openPeriods: OpenPeriodOption[]
  currentCredits: number
  availableSections: SectionDetail[]
  registrations: MyRegistrationItem[]
}

type StaffRegistration = {
  id: number
  studentId: number
  studentCode: string
  studentName: string
  courseSectionId: number
  sectionCode: string
  courseId: number
  courseCode: string
  courseName: string
  credits: number
  registrationPeriodId: number
  semesterId: number
  status: number
  registeredAt: string
  totalScore: number | null
  isPassed: boolean
  resultPublishedAt: string | null
}

type SectionStat = {
  courseSectionId: number
  sectionCode: string
  courseCode: string
  courseName: string
  credits: number
  registeredCount: number
  maxStudents: number
  status: number
}

type PeriodStatistics = {
  period: Period
  totalActiveRegistrations: number
  totalCancelledRegistrations: number
  distinctStudents: number
  belowMinCreditsStudents: number
  fullSectionsCount: number
  sections: SectionStat[]
}

type SectionSummary = {
  id: number
  code: string
  courseId: number
  semesterId: number
  registeredCount: number
  maxStudents: number
  status: number
}

type SectionResultRow = {
  courseRegistrationId: number
  studentId: number
  studentCode: string
  fullName: string
  totalScore: number | null
  isPassed: boolean
  publishedAt: string | null
}

const SECTION_STATUS = ['', 'Dự kiến', 'Đang mở ĐK', 'Đã đóng', 'Đã hủy']

function formatDateTime(iso: string) {
  const date = new Date(iso)
  return Number.isNaN(date.getTime()) ? iso : date.toLocaleString('vi-VN', { hour12: false })
}

function toLocalInputValue(iso: string) {
  const date = new Date(iso)
  if (Number.isNaN(date.getTime())) return ''
  const pad = (n: number) => String(n).padStart(2, '0')
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`
}

function periodStatus(p: Period) {
  const now = Date.now()
  const open = new Date(p.openAt).getTime()
  const close = new Date(p.closeAt).getTime()
  if (now < open) return { label: 'Sắp mở', color: 'blue' }
  if (now >= close) return { label: 'Đã đóng', color: 'default' }
  return { label: 'Đang mở', color: 'green' }
}

function normalizeContext(raw: Partial<MyContext> | null | undefined): MyContext {
  const period = raw?.period ?? null
  const openPeriods = Array.isArray(raw?.openPeriods)
    ? raw.openPeriods
    : period ? [period] : []

  return {
    studentCode: raw?.studentCode ?? '',
    fullName: raw?.fullName ?? '',
    trainingTypeName: raw?.trainingTypeName ?? '',
    period,
    openPeriods,
    currentCredits: raw?.currentCredits ?? 0,
    availableSections: Array.isArray(raw?.availableSections) ? raw.availableSections : [],
    registrations: Array.isArray(raw?.registrations) ? raw.registrations : [],
  }
}

// ---- Student view: browse open sections, register, cancel, switch ----

export function MyRegistration() {
  const { run, holder, toast } = useRun()
  const [ctx, setCtx] = useState<MyContext | null>(null)
  const [selectedPeriodId, setSelectedPeriodId] = useState<number>()
  const [error, setError] = useState<string | null>(null)
  const [loading, setLoading] = useState(true)
  const [busyId, setBusyId] = useState<number | null>(null)
  const [search, setSearch] = useState('')
  const [onlyEligible, setOnlyEligible] = useState(false)
  const [switching, setSwitching] = useState<MyRegistrationItem | null>(null)
  const [targetSectionId, setTargetSectionId] = useState<number>()

  const load = useCallback(async (periodId?: number) => {
    setLoading(true)
    setError(null)
    try {
      const q = periodId ? `?periodId=${periodId}` : ''
      const response = await api<Partial<MyContext>>(`/me/registration-context${q}`)
      const data = normalizeContext(response)
      setCtx(data)
      if (data.period && !periodId) setSelectedPeriodId(data.period.id)
    } catch (e) {
      setCtx(null)
      setError((e as Error).message)
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => { void load(selectedPeriodId) }, [load, selectedPeriodId])

  const filteredSections = useMemo(() => {
    if (!ctx) return []
    const q = search.trim().toLowerCase()
    return ctx.availableSections.filter((s) => {
      if (onlyEligible && s.blockReason !== null) return false
      if (!q) return true
      return s.code.toLowerCase().includes(q) || s.courseCode.toLowerCase().includes(q) || s.courseName.toLowerCase().includes(q)
    })
  }, [ctx, search, onlyEligible])

  const switchCandidates = useMemo(() => {
    if (!ctx || !switching) return []
    return ctx.availableSections.filter((s) => s.courseId === switching.courseId && s.id !== switching.courseSectionId)
  }, [ctx, switching])

  const register = (sectionId: number) => run(async () => {
    setBusyId(sectionId)
    try {
      await api('/course-registrations', 'POST', { courseSectionId: sectionId, periodId: ctx?.period?.id ?? null })
      toast.success('Đăng ký học phần thành công.')
      await load(selectedPeriodId)
    } finally {
      setBusyId(null)
    }
  })

  const cancel = (registrationId: number) => run(async () => {
    setBusyId(registrationId)
    try {
      await api(`/course-registrations/${registrationId}`, 'DELETE')
      toast.success('Đã hủy đăng ký học phần.')
      await load(selectedPeriodId)
    } finally {
      setBusyId(null)
    }
  })

  const confirmSwitch = () => run(async () => {
    if (!switching || !targetSectionId) return
    setBusyId(switching.id)
    try {
      await api(`/course-registrations/${switching.id}/switch`, 'POST', { courseSectionId: targetSectionId })
      toast.success('Đã đổi lớp học phần.')
      setSwitching(null)
      setTargetSectionId(undefined)
      await load(selectedPeriodId)
    } finally {
      setBusyId(null)
    }
  })

  if (error) {
    return (
      <>
        {holder}
        <Alert type="warning" showIcon message="Không thể mở đăng ký học phần" description={error} />
      </>
    )
  }

  if (loading && !ctx) {
    return (
      <div className="flex min-h-48 items-center justify-center">
        {holder}
        <Spin tip="Đang tải thông tin đăng ký học phần..." />
      </div>
    )
  }

  const period = ctx?.period ?? null
  const maxCredits = period?.maxCredits ?? 25
  const minCredits = period?.minCredits ?? 14
  const currentCredits = ctx?.currentCredits ?? 0
  const percent = maxCredits > 0 ? Math.min(100, Math.round((currentCredits / maxCredits) * 100)) : 0

  return (
    <div className="space-y-5">
      {holder}
      {ctx && (
        <Card size="small" className="border-slate-200 bg-slate-50">
          <div className="flex flex-col justify-between gap-4 lg:flex-row lg:items-center">
            <Descriptions size="small" column={{ xs: 1, sm: 2 }} className="flex-1">
              <Descriptions.Item label="Người học">{ctx.studentCode} – {ctx.fullName}</Descriptions.Item>
              <Descriptions.Item label="Loại hình">{ctx.trainingTypeName || '—'}</Descriptions.Item>
              <Descriptions.Item label="Đợt / Học kỳ">
                {ctx.openPeriods.length > 1 ? (
                  <Select
                    size="small"
                    className="w-64"
                    value={period?.id}
                    onChange={(id) => setSelectedPeriodId(id)}
                    options={ctx.openPeriods.map((p) => ({
                      value: p.id,
                      label: `${p.semesterCode} – ${p.semesterName} (${p.academicYear})`,
                    }))}
                  />
                ) : period ? `${period.semesterCode} – ${period.semesterName} (${period.academicYear})` : 'Chưa có đợt đang mở'}
              </Descriptions.Item>
              <Descriptions.Item label="Thời hạn đợt">
                {period ? `${formatDateTime(period.openAt)} – ${formatDateTime(period.closeAt)}` : '—'}
              </Descriptions.Item>
            </Descriptions>
            {period && (
              <div className="min-w-64 shrink-0 rounded-lg border border-slate-200 bg-white px-4 py-2.5">
                <div className="flex items-center justify-between gap-4 text-xs font-semibold text-[#10265f]">
                  <span>Tín chỉ đã đăng ký</span>
                  <span>{currentCredits} / {maxCredits} TC (tối thiểu {minCredits})</span>
                </div>
                <Progress percent={percent} showInfo={false} size="small" status={currentCredits < minCredits ? 'active' : 'success'} />
              </div>
            )}
          </div>
        </Card>
      )}

      {!loading && ctx && !period && (
        <Empty description="Hiện chưa có đợt đăng ký học phần nào đang mở cho hệ đào tạo của bạn." />
      )}

      {period && (
        <>
          {currentCredits < minCredits && (
            <Alert type="info" showIcon
              message={`Tổng số tín chỉ hiện tại (${currentCredits} TC) đang thấp hơn mức tối thiểu (${minCredits} TC) của đợt đăng ký.`} />
          )}

          <section>
            <h2 className="mb-3 mt-0 text-lg font-bold text-[#10265f]">Học phần đã đăng ký ({ctx?.registrations.length ?? 0})</h2>
            <Table<MyRegistrationItem>
              rowKey="id"
              loading={loading}
              dataSource={ctx?.registrations ?? []}
              pagination={false}
              scroll={{ x: true }}
              locale={{ emptyText: 'Bạn chưa đăng ký lớp học phần nào trong đợt này.' }}
              columns={[
                { title: 'Mã lớp', dataIndex: 'sectionCode' },
                { title: 'Mã HP', dataIndex: 'courseCode' },
                { title: 'Tên học phần', dataIndex: 'courseName' },
                { title: 'Tín chỉ', dataIndex: 'credits', width: 80 },
                { title: 'Giảng viên', dataIndex: 'lecturerName', render: (v: string | null) => v ?? 'Chưa phân công' },
                { title: 'Lịch học', dataIndex: 'scheduleSummary', render: (v: string | null) => v ?? 'Chưa công bố lịch' },
                { title: 'Thời điểm ĐK', dataIndex: 'registeredAt', render: (v: string) => formatDateTime(v) },
                {
                  title: '',
                  width: 170,
                  render: (_, r) => (
                    <Space size="small">
                      <Button type="link" onClick={() => { setSwitching(r); setTargetSectionId(undefined) }}>Đổi lớp</Button>
                      <Popconfirm title={`Hủy đăng ký lớp ${r.sectionCode}?`} okText="Hủy lớp" cancelText="Đóng"
                        onConfirm={() => void cancel(r.id)}>
                        <Button type="link" danger loading={busyId === r.id}>Hủy</Button>
                      </Popconfirm>
                    </Space>
                  ),
                },
              ]}
            />
          </section>

          <section>
            <div className="mb-3 flex flex-wrap items-center justify-between gap-3">
              <h2 className="m-0 text-lg font-bold text-[#10265f]">Lớp học phần đang mở ({filteredSections.length})</h2>
              <Space wrap>
                <Input.Search
                  placeholder="Tìm mã lớp, mã hoặc tên học phần"
                  allowClear
                  value={search}
                  onChange={(e) => setSearch(e.target.value)}
                  className="w-72"
                />
                <span className="inline-flex items-center gap-2 text-sm text-slate-600">
                  <Switch size="small" checked={onlyEligible} onChange={setOnlyEligible} /> Chỉ lớp đủ điều kiện
                </span>
              </Space>
            </div>
            {!loading && ctx && ctx.availableSections.length === 0 && (
              <Alert
                type="warning"
                showIcon
                className="mb-3"
                message={`Học kỳ ${period.semesterCode} – ${period.semesterName} chưa có lớp học phần nào hiển thị cho bạn.`}
                description="Để lớp học phần xuất hiện ở đây, nhân viên đào tạo cần mở lớp thuộc đúng học kỳ này, chuyển trạng thái lớp sang 'Đang mở đăng ký', và học phần đó phải nằm trong chương trình đào tạo của bạn."
              />
            )}
            <Table<SectionDetail>
              rowKey="id"
              loading={loading}
              dataSource={filteredSections}
              pagination={{ pageSize: 10 }}
              scroll={{ x: true }}
              locale={{ emptyText: 'Không có lớp học phần phù hợp.' }}
              columns={[
                { title: 'Mã lớp', dataIndex: 'code' },
                { title: 'Mã HP', dataIndex: 'courseCode' },
                { title: 'Tên học phần', dataIndex: 'courseName' },
                { title: 'TC', dataIndex: 'credits', width: 65 },
                { title: 'Giảng viên', dataIndex: 'lecturerName', render: (v: string | null) => v ?? 'Chưa phân công' },
                { title: 'Lịch học', dataIndex: 'scheduleSummary', render: (v: string | null) => v ?? 'Chưa công bố lịch' },
                { title: 'Sĩ số', render: (_, s) => `${s.registeredCount} / ${s.maxStudents}` },
                {
                  title: 'Điều kiện',
                  render: (_, s) => s.blockReason
                    ? <Tag color={s.hasScheduleConflict ? 'orange' : 'red'}>{s.blockReason}</Tag>
                    : <Tag color="green">Đủ điều kiện</Tag>,
                },
                {
                  title: '',
                  width: 110,
                  render: (_, s) => (
                    <Button
                      type="primary"
                      size="small"
                      disabled={s.blockReason !== null}
                      loading={busyId === s.id}
                      onClick={() => void register(s.id)}
                    >
                      Đăng ký
                    </Button>
                  ),
                },
              ]}
            />
          </section>
        </>
      )}

      <Modal
        open={switching !== null}
        title={`Đổi lớp học phần: ${switching?.courseCode} – ${switching?.courseName}`}
        okText="Xác nhận đổi lớp"
        cancelText="Đóng"
        okButtonProps={{ disabled: !targetSectionId, loading: busyId === switching?.id }}
        onOk={() => void confirmSwitch()}
        onCancel={() => { setSwitching(null); setTargetSectionId(undefined) }}
      >
        {switchCandidates.length === 0 ? (
          <Empty description="Không còn lớp học phần khác của môn này đang mở để đổi." />
        ) : (
          <div className="space-y-3">
            <p className="m-0 text-sm text-slate-600">
              Lớp hiện tại: <strong>{switching?.sectionCode}</strong> ({switching?.scheduleSummary ?? 'Chưa có lịch'}).
              Chọn lớp mới muốn chuyển sang:
            </p>
            <Select
              className="w-full"
              placeholder="Chọn lớp học phần mới"
              value={targetSectionId}
              onChange={setTargetSectionId}
              options={switchCandidates.map((s) => ({
                value: s.id,
                disabled: s.registeredCount >= s.maxStudents || s.hasScheduleConflict,
                label: `${s.code} · ${s.registeredCount}/${s.maxStudents} · ${s.scheduleSummary ?? 'Chưa có lịch'}${s.registeredCount >= s.maxStudents ? ' (Đầy)' : s.hasScheduleConflict ? ' (Trùng lịch)' : ''}`,
              }))}
            />
          </div>
        )}
      </Modal>
    </div>
  )
}

// ---- Staff view: periods, registration list, statistics ----

export function RegistrationManagement() {
  const { run, holder, toast } = useRun()
  const [activeTab, setActiveTab] = useState('periods')
  const [semesters] = useLookup('semesters', run)
  const [trainingTypes] = useLookup('training-types', run)

  // Periods tab
  const [periods, setPeriods] = useState<Paged<Period>>({ items: [], total: 0 })
  const [periodPage, setPeriodPage] = useState(1)
  const [periodSemesterFilter, setPeriodSemesterFilter] = useState<number>()
  const [editingPeriod, setEditingPeriod] = useState<Period | 'new' | null>(null)
  const [periodForm] = Form.useForm()

  // Registrations list tab
  const [regList, setRegList] = useState<Paged<StaffRegistration>>({ items: [], total: 0 })
  const [regPage, setRegPage] = useState(1)
  const [regSemesterFilter, setRegSemesterFilter] = useState<number>()
  const [regPeriodFilter, setRegPeriodFilter] = useState<number>()
  const [regStatusFilter, setRegStatusFilter] = useState<number>()
  const [regSearch, setRegSearch] = useState('')

  // Statistics tab
  const [allPeriods, setAllPeriods] = useState<Period[]>([])
  const [statPeriodId, setStatPeriodId] = useState<number>()
  const [stats, setStats] = useState<PeriodStatistics | null>(null)

  const loadPeriods = useCallback(() => run(async () => {
    const q = new URLSearchParams({ page: String(periodPage), pageSize: '10' })
    if (periodSemesterFilter) q.set('semesterId', String(periodSemesterFilter))
    setPeriods(await api(`/registration-periods?${q}`))
  }), [periodPage, periodSemesterFilter, run])

  const loadAllPeriods = useCallback(() => run(async () => {
    const res = await api<Paged<Period>>('/registration-periods?page=1&pageSize=100')
    setAllPeriods(res.items)
    setStatPeriodId((prev) => prev ?? res.items[0]?.id)
  }), [run])

  const loadRegistrations = useCallback(() => run(async () => {
    const q = new URLSearchParams({ page: String(regPage), pageSize: '10' })
    if (regSemesterFilter) q.set('semesterId', String(regSemesterFilter))
    if (regPeriodFilter) q.set('registrationPeriodId', String(regPeriodFilter))
    if (regStatusFilter) q.set('status', String(regStatusFilter))
    if (regSearch.trim()) q.set('search', regSearch.trim())
    setRegList(await api(`/course-registrations?${q}`))
  }), [regPage, regSemesterFilter, regPeriodFilter, regStatusFilter, regSearch, run])

  const loadStats = useCallback(() => {
    if (!statPeriodId) { setStats(null); return }
    void run(async () => setStats(await api<PeriodStatistics>(`/registration-periods/${statPeriodId}/statistics`)))
  }, [statPeriodId, run])

  useEffect(() => { void loadPeriods() }, [loadPeriods])
  useEffect(() => { void loadAllPeriods() }, [loadAllPeriods])
  useEffect(() => { if (activeTab === 'list') void loadRegistrations() }, [activeTab, loadRegistrations])
  useEffect(() => { if (activeTab === 'stats') loadStats() }, [activeTab, loadStats])

  const openPeriod = (p: Period | 'new') => {
    periodForm.resetFields()
    if (p === 'new') {
      periodForm.setFieldsValue({ semesterId: periodSemesterFilter, minCredits: 14, maxCredits: 25 })
    } else {
      periodForm.setFieldsValue({
        semesterId: p.semesterId,
        trainingTypeId: p.trainingTypeId,
        openAt: toLocalInputValue(p.openAt),
        closeAt: toLocalInputValue(p.closeAt),
        minCredits: p.minCredits,
        maxCredits: p.maxCredits,
      })
    }
    setEditingPeriod(p)
  }

  const savePeriod = (v: { semesterId: number; trainingTypeId: number; openAt: string; closeAt: string; minCredits?: number; maxCredits?: number }) =>
    run(async () => {
      const body = {
        semesterId: v.semesterId,
        trainingTypeId: v.trainingTypeId,
        openAt: new Date(v.openAt).toISOString(),
        closeAt: new Date(v.closeAt).toISOString(),
        minCredits: v.minCredits ?? null,
        maxCredits: v.maxCredits ?? null,
      }
      if (editingPeriod === 'new') await api('/registration-periods', 'POST', body)
      else await api(`/registration-periods/${(editingPeriod as Period).id}`, 'PUT', body)
      toast.success('Đã lưu đợt đăng ký.')
      setEditingPeriod(null)
      await Promise.all([loadPeriods(), loadAllPeriods()])
    })

  const periodLabel = (p: Period) => `${codeOf(semesters, p.semesterId)} · ${codeOf(trainingTypes, p.trainingTypeId)}`

  return (
    <>
      {holder}
      <Tabs
        activeKey={activeTab}
        onChange={setActiveTab}
        items={[
          {
            key: 'periods',
            label: 'Đợt đăng ký',
            children: (
              <>
                <Space className="mb-4 flex flex-wrap">
                  <Select placeholder="Học kỳ" allowClear options={semesters} className="w-56"
                    onChange={(v) => { setPeriodPage(1); setPeriodSemesterFilter(v) }} />
                  <Button type="primary" onClick={() => openPeriod('new')}>Mở đợt đăng ký</Button>
                </Space>
                <Table<Period>
                  rowKey="id"
                  dataSource={periods.items}
                  scroll={{ x: true }}
                  pagination={{ current: periodPage, pageSize: 10, total: periods.total, onChange: setPeriodPage }}
                  locale={{ emptyText: 'Chưa có đợt đăng ký.' }}
                  columns={[
                    { title: 'Học kỳ', render: (_, p) => codeOf(semesters, p.semesterId) },
                    { title: 'Loại hình ĐT', render: (_, p) => codeOf(trainingTypes, p.trainingTypeId) },
                    { title: 'Mở lúc', dataIndex: 'openAt', render: (v: string) => formatDateTime(v) },
                    { title: 'Đóng lúc', dataIndex: 'closeAt', render: (v: string) => formatDateTime(v) },
                    { title: 'Tín chỉ (Min–Max)', render: (_, p) => `${p.minCredits ?? '—'} – ${p.maxCredits ?? '—'}` },
                    {
                      title: 'Lớp mở ĐK',
                      render: (_, p) => (p.openSectionCount ?? 0) > 0
                        ? <Tag color="blue">{p.openSectionCount} lớp</Tag>
                        : <Tag color="orange">0 lớp mở ĐK</Tag>,
                    },
                    {
                      title: 'Trạng thái',
                      render: (_, p) => {
                        const st = periodStatus(p)
                        return <Tag color={st.color}>{st.label}</Tag>
                      },
                    },
                    {
                      title: '',
                      width: 220,
                      render: (_, p) => (
                        <>
                          <Button type="link" onClick={() => { setStatPeriodId(p.id); setActiveTab('stats') }}>Thống kê</Button>
                          <Button type="link" onClick={() => openPeriod(p)}>Sửa</Button>
                          <Popconfirm title="Xóa đợt đăng ký này?" okText="Xóa" cancelText="Hủy"
                            onConfirm={() => run(async () => { await api(`/registration-periods/${p.id}`, 'DELETE'); await Promise.all([loadPeriods(), loadAllPeriods()]) })}>
                            <Button type="link" danger>Xóa</Button>
                          </Popconfirm>
                        </>
                      ),
                    },
                  ]}
                />
              </>
            ),
          },
          {
            key: 'list',
            label: 'Danh sách đăng ký',
            children: (
              <>
                <Space className="mb-4 flex flex-wrap">
                  <Select placeholder="Học kỳ" allowClear options={semesters} className="w-48"
                    onChange={(v) => { setRegPage(1); setRegSemesterFilter(v) }} />
                  <Select placeholder="Đợt đăng ký" allowClear className="w-56"
                    options={allPeriods.map((p) => ({ value: p.id, label: periodLabel(p) }))}
                    onChange={(v) => { setRegPage(1); setRegPeriodFilter(v) }} />
                  <Select placeholder="Trạng thái" allowClear className="w-40"
                    options={[{ value: 1, label: 'Đang hiệu lực' }, { value: 2, label: 'Đã hủy' }]}
                    onChange={(v) => { setRegPage(1); setRegStatusFilter(v) }} />
                  <Input.Search placeholder="Tìm SV, lớp, học phần" allowClear className="w-64"
                    onSearch={(v) => { setRegPage(1); setRegSearch(v) }} />
                </Space>
                <Table<StaffRegistration>
                  rowKey="id"
                  dataSource={regList.items}
                  scroll={{ x: true }}
                  pagination={{ current: regPage, pageSize: 10, total: regList.total, onChange: setRegPage }}
                  locale={{ emptyText: 'Chưa có lượt đăng ký.' }}
                  columns={[
                    { title: 'Mã SV', dataIndex: 'studentCode' },
                    { title: 'Họ tên', dataIndex: 'studentName' },
                    { title: 'Mã lớp', dataIndex: 'sectionCode' },
                    { title: 'Học phần', render: (_, r) => `${r.courseCode} – ${r.courseName}` },
                    { title: 'TC', dataIndex: 'credits', width: 65 },
                    { title: 'Học kỳ', render: (_, r) => codeOf(semesters, r.semesterId) },
                    {
                      title: 'Trạng thái',
                      render: (_, r) => <Tag color={r.status === 1 ? 'green' : 'default'}>{r.status === 1 ? 'Đang hiệu lực' : 'Đã hủy'}</Tag>,
                    },
                    { title: 'Thời điểm ĐK', dataIndex: 'registeredAt', render: (v: string) => formatDateTime(v) },
                    {
                      title: 'Kết quả',
                      render: (_, r) => r.totalScore === null
                        ? <span className="text-slate-400">Chưa có</span>
                        : <Tag color={r.isPassed ? 'green' : 'red'}>{r.totalScore} ({r.isPassed ? 'Đạt' : 'Chưa đạt'}{r.resultPublishedAt ? '' : ' · Nháp'})</Tag>,
                    },
                  ]}
                />
              </>
            ),
          },
          {
            key: 'stats',
            label: 'Thống kê đăng ký',
            children: (
              <div className="space-y-4">
                <Space className="flex flex-wrap">
                  <Select
                    placeholder="Chọn đợt đăng ký"
                    className="w-72"
                    value={statPeriodId}
                    onChange={setStatPeriodId}
                    options={allPeriods.map((p) => ({ value: p.id, label: periodLabel(p) }))}
                  />
                  <Button onClick={loadStats} disabled={!statPeriodId}>Làm mới</Button>
                </Space>

                {!stats ? (
                  <Empty description="Chọn một đợt đăng ký để xem thống kê." />
                ) : (
                  <>
                    <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-5">
                      <Card size="small"><Statistic title="Đăng ký hiệu lực" value={stats.totalActiveRegistrations} /></Card>
                      <Card size="small"><Statistic title="Lượt đã hủy" value={stats.totalCancelledRegistrations} /></Card>
                      <Card size="small"><Statistic title="Sinh viên đã ĐK" value={stats.distinctStudents} /></Card>
                      <Card size="small"><Statistic title="SV dưới mức tối thiểu" value={stats.belowMinCreditsStudents} /></Card>
                      <Card size="small"><Statistic title="Lớp đủ sĩ số" value={stats.fullSectionsCount} /></Card>
                    </div>
                    <Table<SectionStat>
                      rowKey="courseSectionId"
                      dataSource={stats.sections}
                      scroll={{ x: true }}
                      pagination={{ pageSize: 10 }}
                      locale={{ emptyText: 'Chưa có lớp học phần trong học kỳ.' }}
                      columns={[
                        { title: 'Mã lớp', dataIndex: 'sectionCode' },
                        { title: 'Học phần', render: (_, s) => `${s.courseCode} – ${s.courseName}` },
                        { title: 'TC', dataIndex: 'credits', width: 65 },
                        {
                          title: 'Sĩ số / Tỷ lệ lấp đầy',
                          render: (_, s) => {
                            const pct = s.maxStudents > 0 ? Math.min(100, Math.round((s.registeredCount / s.maxStudents) * 100)) : 0
                            return (
                              <div className="flex min-w-44 items-center gap-3">
                                <span className="w-16 shrink-0 text-xs font-semibold">{s.registeredCount}/{s.maxStudents}</span>
                                <Progress percent={pct} size="small" className="m-0 flex-1" />
                              </div>
                            )
                          },
                        },
                        { title: 'Trạng thái lớp', dataIndex: 'status', render: (v: number) => <Tag>{SECTION_STATUS[v] ?? v}</Tag> },
                      ]}
                    />
                  </>
                )}
              </div>
            ),
          },
        ]}
      />

      <Modal
        open={editingPeriod !== null}
        title={editingPeriod === 'new' ? 'Mở đợt đăng ký học phần' : 'Sửa đợt đăng ký học phần'}
        okText="Lưu"
        cancelText="Hủy"
        onOk={() => periodForm.submit()}
        onCancel={() => setEditingPeriod(null)}
        forceRender
      >
        <Form form={periodForm} layout="vertical" onFinish={savePeriod} requiredMark={false}>
          <Form.Item name="semesterId" label="Học kỳ" rules={[{ required: true, message: 'Chọn học kỳ' }]}>
            <Select showSearch optionFilterProp="label" options={semesters} />
          </Form.Item>
          <Form.Item name="trainingTypeId" label="Loại hình đào tạo" rules={[{ required: true, message: 'Chọn loại hình' }]}>
            <Select showSearch optionFilterProp="label" options={trainingTypes} />
          </Form.Item>
          <Space className="flex flex-wrap" align="start">
            <Form.Item name="openAt" label="Thời điểm mở" rules={[{ required: true, message: 'Chọn thời điểm mở' }]}>
              <Input type="datetime-local" />
            </Form.Item>
            <Form.Item name="closeAt" label="Thời điểm đóng" rules={[{ required: true, message: 'Chọn thời điểm đóng' }]}>
              <Input type="datetime-local" />
            </Form.Item>
          </Space>
          <Space className="flex flex-wrap" align="start">
            <Form.Item name="minCredits" label="Tín chỉ tối thiểu">
              <InputNumber min={0} max={999} step={0.5} />
            </Form.Item>
            <Form.Item name="maxCredits" label="Tín chỉ tối đa">
              <InputNumber min={0.5} max={999} step={0.5} />
            </Form.Item>
          </Space>
        </Form>
      </Modal>
    </>
  )
}

// ---- Staff view: enter and publish course results ----

export function SectionResults() {
  const { run, holder, toast } = useRun()
  const [semesters] = useLookup('semesters', run)
  const [courses] = useLookup('courses', run)
  const [semesterId, setSemesterId] = useState<number>()
  const [sections, setSections] = useState<SectionSummary[]>([])
  const [sectionId, setSectionId] = useState<number>()
  const [rows, setRows] = useState<SectionResultRow[]>([])
  const [loading, setLoading] = useState(false)

  useEffect(() => {
    void run(async () => {
      const q = new URLSearchParams({ page: '1', pageSize: '100' })
      if (semesterId) q.set('semesterId', String(semesterId))
      const res = await api<Paged<SectionSummary>>(`/course-sections?${q}`)
      setSections(res.items)
      setSectionId((prev) => res.items.some((s) => s.id === prev) ? prev : res.items[0]?.id)
    })
  }, [semesterId, run])

  const loadRows = useCallback(async () => {
    if (!sectionId) { setRows([]); return }
    setLoading(true)
    try {
      setRows(await api<SectionResultRow[]>(`/course-sections/${sectionId}/results`))
    } catch (e) {
      toast.error((e as Error).message)
    } finally {
      setLoading(false)
    }
  }, [sectionId, toast])

  useEffect(() => { void loadRows() }, [loadRows])

  const updateRow = (registrationId: number, patch: Partial<SectionResultRow>) => {
    setRows((prev) => prev.map((r) => r.courseRegistrationId === registrationId ? { ...r, ...patch } : r))
  }

  const saveDraft = () => run(async () => {
    if (!sectionId) return
    const editable = rows.filter((r) => r.publishedAt === null)
    const saved = await api<SectionResultRow[]>(`/course-sections/${sectionId}/results`, 'PUT', {
      items: editable.map((r) => ({
        courseRegistrationId: r.courseRegistrationId,
        totalScore: r.totalScore,
        isPassed: r.isPassed,
      })),
    })
    setRows(saved)
    toast.success('Đã lưu bảng điểm.')
  })

  const publish = () => run(async () => {
    if (!sectionId) return
    const saved = await api<SectionResultRow[]>(`/course-sections/${sectionId}/results/publish`, 'POST')
    setRows(saved)
    toast.success('Đã công bố kết quả học phần.')
  })

  const hasEditable = rows.some((r) => r.publishedAt === null)
  const hasPublishable = rows.some((r) => r.publishedAt === null && r.totalScore !== null)

  return (
    <div className="space-y-4">
      {holder}
      <Alert type="info" showIcon
        message="Ngưỡng gợi ý đạt tạm tính từ 4.0 điểm (thang 0–10); bạn có thể điều chỉnh trạng thái Đạt trước khi công bố. Sau khi công bố, kết quả được dùng để xét điều kiện tiên quyết." />
      <Space className="flex flex-wrap">
        <Select placeholder="Lọc theo học kỳ" allowClear options={semesters} className="w-56"
          onChange={(v) => setSemesterId(v)} />
        <Select
          placeholder="Chọn lớp học phần"
          showSearch
          optionFilterProp="label"
          className="w-80"
          value={sectionId}
          onChange={setSectionId}
          options={sections.map((s) => ({
            value: s.id,
            label: `${s.code} · ${codeOf(courses, s.courseId)} (${s.registeredCount}/${s.maxStudents})`,
          }))}
        />
        <Button type="primary" disabled={!hasEditable} onClick={() => void saveDraft()}>Lưu điểm</Button>
        <Popconfirm title="Công bố các điểm đã nhập của lớp này?" okText="Công bố" cancelText="Hủy"
          onConfirm={() => void publish()}>
          <Button disabled={!hasPublishable}>Công bố kết quả</Button>
        </Popconfirm>
      </Space>

      <Table<SectionResultRow>
        rowKey="courseRegistrationId"
        loading={loading}
        dataSource={rows}
        pagination={false}
        scroll={{ x: true }}
        locale={{ emptyText: sectionId ? 'Lớp học phần chưa có sinh viên đăng ký hiệu lực.' : 'Chọn lớp học phần để nhập điểm.' }}
        columns={[
          { title: 'Mã sinh viên', dataIndex: 'studentCode' },
          { title: 'Họ tên', dataIndex: 'fullName' },
          {
            title: 'Điểm tổng kết (0–10)',
            width: 190,
            render: (_, r) => (
              <InputNumber
                min={0}
                max={10}
                step={0.25}
                precision={2}
                disabled={r.publishedAt !== null}
                value={r.totalScore}
                onChange={(val) => updateRow(r.courseRegistrationId, {
                  totalScore: val,
                  isPassed: val !== null && val >= 4,
                })}
              />
            ),
          },
          {
            title: 'Đạt học phần',
            width: 130,
            render: (_, r) => (
              <Switch
                checked={r.isPassed}
                disabled={r.publishedAt !== null || r.totalScore === null}
                checkedChildren="Đạt"
                unCheckedChildren="Không đạt"
                onChange={(checked) => updateRow(r.courseRegistrationId, { isPassed: checked })}
              />
            ),
          },
          {
            title: 'Trạng thái',
            render: (_, r) => r.publishedAt
              ? <Tag color="green">Đã công bố ({formatDateTime(r.publishedAt)})</Tag>
              : r.totalScore !== null
                ? <Tag color="blue">Chờ công bố</Tag>
                : <Tag>Chưa nhập</Tag>,
          },
        ]}
      />
    </div>
  )
}
