import {
  ArrowRightOutlined,
  BarChartOutlined,
  BookOutlined,
  CalendarOutlined,
  CheckCircleOutlined,
  ClockCircleOutlined,
  ClusterOutlined,
  FileTextOutlined,
  LineChartOutlined,
  ReadOutlined,
  RobotOutlined,
  ScheduleOutlined,
  TeamOutlined,
  ThunderboltOutlined,
} from '@ant-design/icons'
import { Modal, Select, Spin } from 'antd'
import { type ReactNode, useCallback, useEffect, useState } from 'react'
import { useRun } from './Accounts'
import { api, can, userName } from './api'

type Paged<T> = { items: T[]; total: number }
type CurriculumItem = { id: number; status: number }
type TimetableItem = { id: number; semesterId: number; version: number; status: number; entryCount: number }
type SemesterItem = { id: number; code: string; name: string; academicYear: string; startDate: string; endDate: string }
type CohortItem = { id: number; code: string; name: string; admissionYear: number }

type DashboardState = {
  loading: boolean
  students: number | null
  sections: number | null
  curriculumsTotal: number | null
  curriculumsApproved: number | null
  scheduleEntries: number | null
  timetablesCount: number | null
  semesters: SemesterItem[]
  cohorts: CohortItem[]
}

type EnrollmentBar = { year: string; enrolled: number; target: number }
type TrainingSlice = { label: string; percent: number; color: string }
type ScheduleEvent = { day: string; month: string; title: string; subtitle: string }
type ActivityItem = { time: string; text: string; dotColor: string }

const SAMPLE_ENROLLMENT_5Y: EnrollmentBar[] = [
  { year: '2021', enrolled: 12500, target: 12000 },
  { year: '2022', enrolled: 14200, target: 13600 },
  { year: '2023', enrolled: 15800, target: 15100 },
  { year: '2024', enrolled: 17100, target: 16500 },
  { year: '2025', enrolled: 18750, target: 18000 },
]

const SAMPLE_SLICES: TrainingSlice[] = [
  { label: 'Công nghệ thông tin', percent: 35.2, color: '#2563eb' },
  { label: 'Kỹ thuật – Công nghệ', percent: 32.1, color: '#e58891' },
  { label: 'Kinh tế – Quản trị', percent: 20.5, color: '#f5ad42' },
  { label: 'Khác', percent: 12.2, color: '#2cc4b5' },
]

const SAMPLE_SCHEDULE_EVENTS: ScheduleEvent[] = [
  { day: '15', month: 'Th12', title: 'Hạn đăng ký học phần HK2', subtitle: 'Dành cho sinh viên khóa 2023 trở về sau' },
  { day: '17', month: 'Th12', title: 'Họp Hội đồng Tuyển sinh', subtitle: 'Phòng Đào tạo – 09:00, Phòng họp A1' },
  { day: '20', month: 'Th12', title: 'Công bố kết quả học tập HK1', subtitle: 'Trên cổng thông tin đào tạo' },
]

const SAMPLE_ACTIVITIES: ActivityItem[] = [
  { time: '14:30', text: 'Duyệt kế hoạch mở lớp học phần HK2', dotColor: '#14b8a6' },
  { time: '13:45', text: 'Cập nhật chương trình đào tạo ngành CNTT', dotColor: '#f59e0b' },
  { time: '11:20', text: 'Xuất báo cáo thống kê đào tạo', dotColor: '#38bdf8' },
  { time: '10:15', text: 'Thêm mới lớp học phần HK2-2025', dotColor: '#ef4444' },
]

const AI_MODULES = [
  { title: 'AI tối ưu thời khóa biểu', desc: 'Đề xuất phương án xếp lịch theo ràng buộc phòng học, giảng viên và khung giờ.', href: '#timetables' },
  { title: 'AI Chatbot hỗ trợ đào tạo', desc: 'Tra cứu quy chế, lịch học và thông tin đào tạo theo quyền truy cập.', href: '#courses' },
  { title: 'AI gợi ý học phần & lộ trình', desc: 'Tham khảo kế hoạch học tập phù hợp điều kiện tiên quyết và tiến độ CTĐT.', href: '#curriculums' },
  { title: 'AI phân tích dữ liệu đào tạo', desc: 'Theo dõi xu hướng lớp học phần, tải giảng dạy và cảnh báo sớm.', href: '#plans' },
]

function Sparkline({ color, points }: { color: string; points: string }) {
  const id = `spark-${color.replace('#', '')}`
  return (
    <svg viewBox="0 0 96 34" className="h-8 w-24 shrink-0 overflow-visible" aria-hidden>
      <defs>
        <linearGradient id={id} x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stopColor={color} stopOpacity="0.28" />
          <stop offset="100%" stopColor={color} stopOpacity="0.02" />
        </linearGradient>
      </defs>
      <path d={`M0,34 L${points} L96,34 Z`} fill={`url(#${id})`} />
      <polyline points={points} fill="none" stroke={color} strokeWidth="2.2" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  )
}

function CampusIllustration() {
  return (
    <svg viewBox="0 0 360 120" className="pointer-events-none h-28 w-80 shrink-0 select-none" aria-hidden>
      <defs>
        <linearGradient id="campusSky" x1="0" y1="0" x2="1" y2="0">
          <stop offset="0%" stopColor="#dbeafe" stopOpacity="0" />
          <stop offset="100%" stopColor="#93c5fd" stopOpacity="0.35" />
        </linearGradient>
      </defs>
      <rect x="0" y="0" width="360" height="120" fill="url(#campusSky)" />
      {/* Main academic building */}
      <rect x="78" y="34" width="184" height="72" rx="4" fill="#f8fafc" stroke="#cbd5e1" strokeWidth="1.2" />
      <rect x="136" y="20" width="68" height="86" rx="4" fill="#ffffff" stroke="#94a3b8" strokeWidth="1.2" />
      <rect x="132" y="16" width="76" height="7" rx="2" fill="#2563eb" opacity="0.8" />
      {/* Windows */}
      {Array.from({ length: 4 }, (_, r) =>
        Array.from({ length: 6 }, (_, c) => (
          <rect key={`l-${r}-${c}`} x={86 + c * 8} y={44 + r * 13} width="5" height="8" rx="1" fill="#93c5fd" />
        )),
      )}
      {Array.from({ length: 5 }, (_, r) =>
        Array.from({ length: 5 }, (_, c) => (
          <rect key={`m-${r}-${c}`} x={145 + c * 11} y={30 + r * 12} width="7" height="8" rx="1" fill="#60a5fa" />
        )),
      )}
      {Array.from({ length: 4 }, (_, r) =>
        Array.from({ length: 6 }, (_, c) => (
          <rect key={`r-${r}-${c}`} x={210 + c * 8} y={44 + r * 13} width="5" height="8" rx="1" fill="#93c5fd" />
        )),
      )}
      <rect x="158" y="90" width="24" height="16" rx="2" fill="#1e3a8a" opacity="0.85" />
      {/* Side wing */}
      <rect x="262" y="54" width="64" height="52" rx="3" fill="#f1f5f9" stroke="#cbd5e1" strokeWidth="1.2" />
      {Array.from({ length: 3 }, (_, r) =>
        Array.from({ length: 4 }, (_, c) => (
          <rect key={`s-${r}-${c}`} x={270 + c * 12} y={62 + r * 12} width="7" height="8" rx="1" fill="#93c5fd" />
        )),
      )}
      {/* Ground and trees */}
      <rect x="44" y="105" width="302" height="5" rx="2.5" fill="#94a3b8" opacity="0.45" />
      {[56, 126, 214, 332].map((cx, i) => (
        <g key={cx}>
          <rect x={cx - 1.5} y={92} width="3" height="14" fill="#64748b" />
          <circle cx={cx} cy={84 + (i % 2) * 3} r={11 - (i % 2) * 2} fill={i % 2 === 0 ? '#22c55e' : '#16a34a'} opacity="0.85" />
        </g>
      ))}
    </svg>
  )
}

function RobotIllustration() {
  return (
    <svg viewBox="0 0 130 120" className="pointer-events-none h-28 w-32 shrink-0 select-none" aria-hidden>
      {/* Lightbulb */}
      <circle cx="24" cy="24" r="10" fill="#fde047" opacity="0.28" />
      <circle cx="24" cy="24" r="6" fill="#fef08a" />
      <rect x="21.5" y="30" width="5" height="3.5" rx="1" fill="#cbd5e1" />
      {/* Robot antenna & head */}
      <line x1="76" y1="10" x2="76" y2="20" stroke="#93c5fd" strokeWidth="3" strokeLinecap="round" />
      <circle cx="76" cy="9" r="4" fill="#60a5fa" />
      <rect x="48" y="20" width="56" height="40" rx="18" fill="#f8fafc" />
      <rect x="55" y="28" width="42" height="24" rx="11" fill="#0f172a" />
      <circle cx="67" cy="40" r="4" fill="#38bdf8" />
      <circle cx="85" cy="40" r="4" fill="#38bdf8" />
      <path d="M71 46 Q76 49 81 46" fill="none" stroke="#38bdf8" strokeWidth="2" strokeLinecap="round" />
      {/* Robot body & laptop */}
      <rect x="52" y="62" width="48" height="40" rx="16" fill="#e2e8f0" />
      <circle cx="76" cy="76" r="7" fill="#3b82f6" opacity="0.25" />
      <circle cx="76" cy="76" r="4" fill="#60a5fa" />
      <polygon points="36,78 72,72 78,104 42,110" fill="#334155" stroke="#94a3b8" strokeWidth="1.5" />
      <circle cx="57" cy="91" r="3" fill="#93c5fd" />
    </svg>
  )
}

function EnrollmentComboChart({ bars }: { bars: EnrollmentBar[] }) {
  const maxVal = Math.max(20000, ...bars.map((b) => Math.max(b.enrolled, b.target)))
  const ticks = [0, 5000, 10000, 15000, 20000]
  const width = 460
  const height = 190
  const padLeft = 36
  const padRight = 14
  const padTop = 22
  const padBottom = 26
  const chartW = width - padLeft - padRight
  const chartH = height - padTop - padBottom
  const step = chartW / bars.length
  const barW = Math.min(34, step * 0.44)
  const yOf = (val: number) => padTop + chartH - (val / maxVal) * chartH
  const linePoints = bars.map((b, i) => `${padLeft + step * i + step / 2},${yOf(b.target)}`).join(' ')

  return (
    <svg viewBox={`0 0 ${width} ${height}`} className="mt-2 w-full overflow-visible" role="img" aria-label="Biểu đồ thống kê tuyển sinh theo năm">
      <defs>
        <linearGradient id="enrollmentBarGrad" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stopColor="#60a5fa" />
          <stop offset="100%" stopColor="#3b82f6" />
        </linearGradient>
      </defs>
      {ticks.map((tick) => {
        const y = yOf(tick)
        return (
          <g key={tick}>
            <line x1={padLeft} y1={y} x2={width - padRight} y2={y} stroke="#e2e8f0" strokeDasharray={tick === 0 ? undefined : '3 3'} />
            <text x={padLeft - 6} y={y + 4} textAnchor="end" fontSize="10" fill="#64748b">
              {tick === 0 ? '0' : `${tick / 1000}k`}
            </text>
          </g>
        )
      })}
      {bars.map((b, i) => {
        const cx = padLeft + step * i + step / 2
        const top = yOf(b.enrolled)
        const h = Math.max(2, padTop + chartH - top)
        return (
          <g key={b.year}>
            <rect x={cx - barW / 2} y={top} width={barW} height={h} rx="4" fill="url(#enrollmentBarGrad)" />
            <text x={cx} y={top - 6} textAnchor="middle" fontSize="10.5" fontWeight="700" fill="#10265f">
              {b.enrolled.toLocaleString('vi-VN')}
            </text>
            <text x={cx} y={height - 6} textAnchor="middle" fontSize="10.5" fill="#475569">
              {b.year}
            </text>
          </g>
        )
      })}
      <polyline points={linePoints} fill="none" stroke="#f59e0b" strokeWidth="2.2" strokeLinecap="round" strokeLinejoin="round" />
      {bars.map((b, i) => {
        const cx = padLeft + step * i + step / 2
        const cy = yOf(b.target)
        return <circle key={`pt-${b.year}`} cx={cx} cy={cy} r="3.5" fill="#f59e0b" stroke="#ffffff" strokeWidth="1.5" />
      })}
    </svg>
  )
}

function TrainingDonut({ slices, centerTotal }: { slices: TrainingSlice[]; centerTotal: string }) {
  const radius = 52
  const circumference = 2 * Math.PI * radius
  const totalPercent = slices.reduce((sum, s) => sum + s.percent, 0) || 100
  let offset = 0

  return (
    <div className="relative grid size-36 shrink-0 place-items-center">
      <svg viewBox="0 0 140 140" className="size-36 -rotate-90" role="img" aria-label="Biểu đồ cơ cấu khối ngành">
        <circle cx="70" cy="70" r={radius} fill="none" stroke="#f1f5f9" strokeWidth="20" />
        {slices.map((slice) => {
          const dash = (slice.percent / totalPercent) * circumference
          const currentOffset = offset
          offset += dash
          return (
            <circle
              key={slice.label}
              cx="70"
              cy="70"
              r={radius}
              fill="none"
              stroke={slice.color}
              strokeWidth="20"
              strokeDasharray={`${dash} ${circumference - dash}`}
              strokeDashoffset={-currentOffset}
            />
          )
        })}
      </svg>
      <div className="absolute text-center">
        <div className="text-xl font-bold leading-tight text-[#10265f]">{centerTotal}</div>
        <div className="text-[11px] font-medium text-slate-500">Sinh viên</div>
      </div>
    </div>
  )
}

export default function AcademicStaffDashboard() {
  const { run, holder, toast } = useRun()
  const [yearWindow, setYearWindow] = useState<5 | 3>(5)
  const [aiModalOpen, setAiModalOpen] = useState(false)
  const [state, setState] = useState<DashboardState>({
    loading: true,
    students: null,
    sections: null,
    curriculumsTotal: null,
    curriculumsApproved: null,
    scheduleEntries: null,
    timetablesCount: null,
    semesters: [],
    cohorts: [],
  })

  const load = useCallback(() => run(async () => {
    const safeGet = <T,>(path: string, enabled = true) =>
      enabled ? api<T>(path).catch(() => null) : Promise.resolve(null)

    const [studentsRes, sectionsRes, curriculumsRes, timetablesRes, semestersRes, cohortsRes] = await Promise.all([
      safeGet<Paged<unknown>>('/students?page=1&pageSize=1', can('people.read')),
      safeGet<Paged<unknown>>('/course-sections?page=1&pageSize=1'),
      safeGet<Paged<CurriculumItem>>('/curriculums?page=1&pageSize=100'),
      safeGet<TimetableItem[]>('/timetables'),
      safeGet<Paged<SemesterItem>>('/semesters?page=1&pageSize=100'),
      safeGet<Paged<CohortItem>>('/cohorts?page=1&pageSize=100'),
    ])

    const curriculums = curriculumsRes?.items ?? []
    const approvedCount = curriculumsRes ? curriculums.filter((c) => c.status === 2).length : null
    const timetables = timetablesRes ?? []
    const publishedEntries = timetables
      .filter((t) => t.status === 3)
      .reduce((sum, t) => sum + t.entryCount, 0)
    const totalEntries = timetables.reduce((sum, t) => sum + t.entryCount, 0)

    setState({
      loading: false,
      students: studentsRes?.total ?? null,
      sections: sectionsRes?.total ?? null,
      curriculumsTotal: curriculumsRes?.total ?? null,
      curriculumsApproved: approvedCount,
      scheduleEntries: timetablesRes ? (publishedEntries > 0 ? publishedEntries : totalEntries) : null,
      timetablesCount: timetablesRes ? timetables.length : null,
      semesters: semestersRes?.items ?? [],
      cohorts: cohortsRes?.items ?? [],
    })
  }), [run])

  useEffect(() => { void load() }, [load])

  const displayName = userName() || 'Cán bộ đào tạo'
  const fmt = (value: number | null) => value === null ? '—' : value.toLocaleString('vi-VN')
  const curriculumRate = state.curriculumsTotal === null || state.curriculumsApproved === null
    ? '—'
    : state.curriculumsTotal === 0
      ? '0%'
      : `${(Math.round((state.curriculumsApproved / state.curriculumsTotal) * 1000) / 10).toString().replace('.', ',')}%`

  const visibleBars = yearWindow === 3 ? SAMPLE_ENROLLMENT_5Y.slice(-3) : SAMPLE_ENROLLMENT_5Y
  const donutTotal = state.students !== null && state.students > 0 ? state.students.toLocaleString('vi-VN') : fmt(state.students)

  const scheduleEvents: ScheduleEvent[] = state.semesters.length > 0
    ? [
        ...state.semesters.slice(0, 2).map((s) => {
          const [year, month, day] = s.startDate.slice(0, 10).split('-')
          return {
            day: day ?? '01',
            month: `Th${Number(month ?? 1)}`,
            title: `Khai giảng ${s.name}`,
            subtitle: `Năm học ${s.academicYear} (${day}/${month}/${year})`,
          }
        }),
        ...SAMPLE_SCHEDULE_EVENTS,
      ].slice(0, 3)
    : SAMPLE_SCHEDULE_EVENTS

  const quickActions: { title: string; href?: string; onClick?: () => void; icon: ReactNode; iconBg: string }[] = [
    { title: 'Quản lý Thời khóa biểu', href: '#timetables', icon: <ScheduleOutlined />, iconBg: 'bg-blue-100 text-blue-600' },
    { title: 'Kế hoạch giảng dạy', href: '#plans', icon: <CheckCircleOutlined />, iconBg: 'bg-emerald-100 text-emerald-600' },
    { title: 'Lớp học phần', href: '#sections', icon: <LineChartOutlined />, iconBg: 'bg-sky-100 text-sky-600' },
    { title: 'Chương trình đào tạo', href: '#curriculums', icon: <FileTextOutlined />, iconBg: 'bg-violet-100 text-violet-600' },
    { title: 'Quản lý học phần', href: '#courses', icon: <BarChartOutlined />, iconBg: 'bg-indigo-100 text-indigo-600' },
    {
      title: 'Trợ lý tư vấn học tập (AI)',
      onClick: () => setAiModalOpen(true),
      icon: <RobotOutlined />,
      iconBg: 'bg-blue-100 text-blue-700',
    },
  ]

  return (
    <div className="space-y-4">
      {holder}

      {/* Welcome Banner */}
      <section className="relative flex flex-col justify-between overflow-hidden rounded-2xl border border-blue-100 bg-gradient-to-r from-[#eef5ff] via-[#ddeaff] to-[#c7ddff] px-5 py-5 text-[#10265f] shadow-sm md:flex-row md:items-center md:px-7 md:py-4">
        <div className="relative z-10 max-w-2xl py-1">
          <h2 className="m-0 text-2xl font-bold tracking-tight text-[#10265f] sm:text-[28px]">
            Xin chào, {displayName}!
          </h2>
          <p className="mb-0 mt-1.5 text-sm text-[#35507d] sm:text-[15px]">
            Chào mừng bạn đến với hệ thống quản lý đào tạo SAMS AI
          </p>
        </div>
        <div className="hidden md:block">
          <CampusIllustration />
        </div>
      </section>

      {/* 4 KPI Cards */}
      <Spin spinning={state.loading} size="small">
        <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
          <div className="flex flex-col justify-between rounded-2xl border border-slate-200/80 bg-white p-4 shadow-sm transition hover:-translate-y-0.5 hover:shadow-md">
            <div className="flex items-center gap-3.5">
              <span className="grid size-12 shrink-0 place-items-center rounded-full bg-gradient-to-br from-[#5293ff] to-[#2563eb] text-xl text-white shadow-sm">
                <TeamOutlined />
              </span>
              <div className="min-w-0">
                <p className="m-0 truncate text-xs font-medium text-slate-500">Tổng số sinh viên</p>
                <p className="m-0 mt-0.5 text-2xl font-bold tracking-tight text-[#10265f]">{fmt(state.students)}</p>
              </div>
            </div>
            <div className="mt-3 flex items-end justify-between gap-2">
              <span className="text-xs font-semibold text-emerald-600">
                {state.students === null ? 'Chưa có quyền xem' : '↑ Đồng bộ hệ thống'}
              </span>
              <Sparkline color="#60a5fa" points="0,28 24,22 48,25 72,11 96,15" />
            </div>
          </div>

          <div className="flex flex-col justify-between rounded-2xl border border-slate-200/80 bg-white p-4 shadow-sm transition hover:-translate-y-0.5 hover:shadow-md">
            <div className="flex items-center gap-3.5">
              <span className="grid size-12 shrink-0 place-items-center rounded-full bg-gradient-to-br from-[#9d75ff] to-[#6d28d9] text-xl text-white shadow-sm">
                <ReadOutlined />
              </span>
              <div className="min-w-0">
                <p className="m-0 truncate text-xs font-medium text-slate-500">Tổng số lớp học phần</p>
                <p className="m-0 mt-0.5 text-2xl font-bold tracking-tight text-[#10265f]">{fmt(state.sections)}</p>
              </div>
            </div>
            <div className="mt-3 flex items-end justify-between gap-2">
              <span className="text-xs font-semibold text-emerald-600">
                {state.sections === null ? 'Chưa có dữ liệu' : '↑ Đang quản lý'}
              </span>
              <Sparkline color="#a78bfa" points="0,27 25,20 48,24 72,14 96,18" />
            </div>
          </div>

          <div className="flex flex-col justify-between rounded-2xl border border-slate-200/80 bg-white p-4 shadow-sm transition hover:-translate-y-0.5 hover:shadow-md">
            <div className="flex items-center gap-3.5">
              <span className="grid size-12 shrink-0 place-items-center rounded-full bg-gradient-to-br from-[#34d399] to-[#059669] text-xl text-white shadow-sm">
                <BookOutlined />
              </span>
              <div className="min-w-0">
                <p className="m-0 truncate text-xs font-medium text-slate-500">Tỷ lệ duyệt CTĐT</p>
                <p className="m-0 mt-0.5 text-2xl font-bold tracking-tight text-[#10265f]">{curriculumRate}</p>
              </div>
            </div>
            <div className="mt-3 flex items-end justify-between gap-2">
              <span className="text-xs font-semibold text-emerald-600">
                {state.curriculumsTotal === null ? 'Chưa có dữ liệu' : `${state.curriculumsApproved}/${state.curriculumsTotal} CTĐT`}
              </span>
              <Sparkline color="#34d399" points="0,29 24,25 48,27 72,13 96,17" />
            </div>
          </div>

          <div className="flex flex-col justify-between rounded-2xl border border-slate-200/80 bg-white p-4 shadow-sm transition hover:-translate-y-0.5 hover:shadow-md">
            <div className="flex items-center gap-3.5">
              <span className="grid size-12 shrink-0 place-items-center rounded-full bg-gradient-to-br from-[#fbbf24] to-[#f97316] text-xl text-white shadow-sm">
                <CalendarOutlined />
              </span>
              <div className="min-w-0">
                <p className="m-0 truncate text-xs font-medium text-slate-500">Lịch học trong TKB</p>
                <p className="m-0 mt-0.5 text-2xl font-bold tracking-tight text-[#10265f]">{fmt(state.scheduleEntries)}</p>
              </div>
            </div>
            <div className="mt-3 flex items-center justify-between gap-2">
              <span className="text-xs text-slate-500">
                {state.timetablesCount === null ? '—' : `${state.timetablesCount} phiên bản TKB`}
              </span>
              <a
                href="#timetables"
                className="inline-flex items-center gap-1 rounded-md bg-amber-50 px-2.5 py-1 text-xs font-semibold text-amber-700 no-underline transition hover:bg-amber-100"
              >
                <ArrowRightOutlined className="text-[10px]" /> Xem chi tiết
              </a>
            </div>
          </div>
        </div>
      </Spin>

      {/* Middle Row: 3 Cards */}
      <div className="grid gap-4 xl:grid-cols-[1.35fr_1.15fr_1fr]">
        {/* Enrollment Stats */}
        <section className="rounded-2xl border border-slate-200/80 bg-white p-5 shadow-sm">
          <div className="flex flex-wrap items-center justify-between gap-2">
            <h3 className="m-0 flex items-center gap-2 text-base font-bold text-[#10265f]">
              <BarChartOutlined className="text-blue-600" /> Thống kê tuyển sinh theo năm
            </h3>
            <Select
              aria-label="Khoảng thời gian thống kê"
              size="small"
              value={yearWindow}
              onChange={(v) => setYearWindow(v)}
              options={[
                { value: 5, label: '5 năm gần nhất' },
                { value: 3, label: '3 năm gần nhất' },
              ]}
              className="w-36"
            />
          </div>
          <div className="mt-2 flex items-center justify-center gap-5 text-xs text-slate-600">
            <span className="inline-flex items-center gap-1.5">
              <i className="inline-block size-2.5 rounded-full bg-blue-500" /> Số lượng tuyển sinh
            </span>
            <span className="inline-flex items-center gap-1.5">
              <i className="inline-block size-2.5 rounded-full bg-amber-500" /> Chỉ tiêu
            </span>
          </div>
          <EnrollmentComboChart bars={visibleBars} />
          <p className="mb-0 mt-1 text-right text-[11px] text-slate-400">
            {state.cohorts.length > 0 ? `Hệ thống hiện có ${state.cohorts.length} khóa tuyển sinh · ` : ''}Số liệu biểu đồ minh họa
          </p>
        </section>

        {/* Training by Major Group */}
        <section className="flex flex-col justify-between rounded-2xl border border-slate-200/80 bg-white p-5 shadow-sm">
          <h3 className="m-0 flex items-center gap-2 text-base font-bold text-[#10265f]">
            <ClusterOutlined className="text-blue-600" /> Tình hình đào tạo theo khối ngành
          </h3>
          <div className="my-4 flex flex-col items-center justify-center gap-5 sm:flex-row">
            <TrainingDonut slices={SAMPLE_SLICES} centerTotal={donutTotal} />
            <ul className="m-0 list-none space-y-2.5 p-0 text-xs sm:text-[13px]">
              {SAMPLE_SLICES.map((slice) => (
                <li key={slice.label} className="flex items-start gap-2 text-slate-700">
                  <i className="mt-1 inline-block size-2.5 shrink-0 rounded-full" style={{ backgroundColor: slice.color }} />
                  <div>
                    <div className="font-medium leading-4 text-[#10265f]">{slice.label}</div>
                    <div className="text-[11px] text-slate-500">({slice.percent}%)</div>
                  </div>
                </li>
              ))}
            </ul>
          </div>
          <p className="m-0 text-right text-[11px] text-slate-400">Tỷ lệ phân bổ minh họa</p>
        </section>

        {/* Upcoming Work Schedule */}
        <section className="rounded-2xl border border-slate-200/80 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between gap-2">
            <h3 className="m-0 flex items-center gap-2 text-base font-bold text-[#10265f]">
              <CalendarOutlined className="text-blue-600" /> Lịch công tác sắp tới
            </h3>
            <a href="#semesters" className="inline-flex items-center gap-1 text-xs font-semibold text-blue-600 no-underline hover:text-blue-700">
              Xem tất cả <ArrowRightOutlined className="text-[10px]" />
            </a>
          </div>
          <div className="mt-4 space-y-4">
            {scheduleEvents.map((ev, index) => (
              <div key={`${ev.day}-${ev.title}`} className="flex gap-3">
                <div className="w-10 shrink-0 text-center">
                  <div className="text-base font-bold leading-5 text-[#10265f]">{ev.day}</div>
                  <div className="text-[11px] font-medium text-slate-500">{ev.month}</div>
                </div>
                <div className="relative flex-1 border-l-2 border-slate-200 pl-3.5 pb-1">
                  <span className={`absolute -left-[6px] top-1.5 size-2.5 rounded-full ring-2 ring-white ${index === 0 ? 'bg-blue-600' : 'bg-blue-400'}`} />
                  <p className="m-0 text-sm font-semibold leading-5 text-[#10265f]">{ev.title}</p>
                  <p className="m-0 mt-0.5 text-xs text-slate-500">{ev.subtitle}</p>
                </div>
              </div>
            ))}
          </div>
        </section>
      </div>

      {/* Bottom Row: 3 Cards */}
      <div className="grid gap-4 xl:grid-cols-[1.15fr_1.15fr_0.95fr]">
        {/* Quick Functions */}
        <section className="rounded-2xl border border-slate-200/80 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between gap-2">
            <h3 className="m-0 flex items-center gap-2 text-base font-bold text-[#10265f]">
              <ThunderboltOutlined className="text-blue-600" /> Các chức năng thường dùng
            </h3>
            <a href="#timetables" aria-label="Đi tới thời khóa biểu" className="text-blue-600 hover:text-blue-700">
              <ArrowRightOutlined />
            </a>
          </div>
          <div className="mt-4 grid gap-2.5 sm:grid-cols-2 lg:grid-cols-3">
            {quickActions.map((item) => {
              const cls = 'flex items-center gap-2.5 rounded-xl bg-[#f4f7fc] px-3 py-3 text-left text-xs font-semibold text-[#10265f] no-underline transition hover:bg-[#e8f0fe]'
              const inner = (
                <>
                  <span className={`grid size-8 shrink-0 place-items-center rounded-lg text-sm ${item.iconBg}`}>{item.icon}</span>
                  <span className="leading-4">{item.title}</span>
                </>
              )
              return item.href ? (
                <a key={item.title} href={item.href} className={cls}>{inner}</a>
              ) : (
                <button key={item.title} type="button" onClick={item.onClick} className={`${cls} cursor-pointer border-0`}>{inner}</button>
              )
            })}
          </div>
        </section>

        {/* Recent Activities */}
        <section className="rounded-2xl border border-slate-200/80 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between gap-2">
            <h3 className="m-0 flex items-center gap-2 text-base font-bold text-[#10265f]">
              <ClockCircleOutlined className="text-blue-600" /> Hoạt động gần đây
            </h3>
            <button
              type="button"
              onClick={() => toast.info('Nhật ký hoạt động chi tiết đang được hoàn thiện.')}
              className="inline-flex cursor-pointer items-center gap-1 border-0 bg-transparent p-0 text-xs font-semibold text-blue-600 hover:text-blue-700"
            >
              Xem tất cả <ArrowRightOutlined className="text-[10px]" />
            </button>
          </div>
          <div className="mt-3 divide-y divide-slate-100">
            {SAMPLE_ACTIVITIES.map((act) => (
              <div key={act.time} className="flex items-center gap-3 py-2.5 text-xs sm:text-[13px]">
                <i className="inline-block size-2 shrink-0 rounded-full" style={{ backgroundColor: act.dotColor }} />
                <span className="w-10 shrink-0 font-semibold text-slate-600">{act.time}</span>
                <span className="truncate text-[#10265f]">{act.text}</span>
              </div>
            ))}
          </div>
        </section>

        {/* SAMS AI Banner Card */}
        <section className="relative flex items-center justify-between overflow-hidden rounded-2xl bg-gradient-to-br from-[#0e2560] via-[#1b46a8] to-[#2e6ff2] p-5 text-white shadow-sm">
          <div className="relative z-10 max-w-[62%]">
            <p className="m-0 text-xl font-bold tracking-tight">SAMS AI</p>
            <p className="mb-0 mt-1.5 text-sm leading-5 text-white/90">
              Đồng hành cùng công tác quản lý đào tạo thông minh hơn!
            </p>
            <button
              type="button"
              onClick={() => setAiModalOpen(true)}
              className="mt-4 inline-flex cursor-pointer items-center gap-1.5 rounded-full border-0 bg-white px-4 py-1.5 text-xs font-bold text-[#10265f] shadow-sm transition hover:bg-blue-50"
            >
              Khám phá AI <ArrowRightOutlined className="text-[11px]" />
            </button>
          </div>
          <RobotIllustration />
          <div className="pointer-events-none absolute -bottom-10 -left-10 size-36 rounded-full bg-white/10 blur-xl" />
        </section>
      </div>

      <Modal
        open={aiModalOpen}
        onCancel={() => setAiModalOpen(false)}
        footer={null}
        title={<span className="font-bold text-[#10265f]"><RobotOutlined className="mr-2 text-blue-600" />Trợ lý & Tính năng SAMS AI</span>}
      >
        <p className="mt-0 text-sm text-slate-600">
          Các nhóm tính năng AI hỗ trợ nghiệp vụ quản lý đào tạo (kết quả đóng vai trò tham khảo, cán bộ đào tạo kiểm tra và phê duyệt):
        </p>
        <div className="space-y-2.5">
          {AI_MODULES.map((m) => (
            <a
              key={m.title}
              href={m.href}
              onClick={() => setAiModalOpen(false)}
              className="block rounded-xl border border-slate-200 bg-slate-50 p-3 text-inherit no-underline transition hover:border-blue-300 hover:bg-blue-50"
            >
              <strong className="block text-sm text-[#10265f]">{m.title}</strong>
              <span className="mt-1 block text-xs text-slate-600">{m.desc}</span>
            </a>
          ))}
        </div>
      </Modal>
    </div>
  )
}
