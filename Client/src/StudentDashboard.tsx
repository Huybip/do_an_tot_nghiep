import {
  AlertOutlined, ArrowRightOutlined, BankOutlined, BellOutlined, BookOutlined, CalendarOutlined, CheckCircleFilled,
  ClockCircleOutlined, CloudOutlined, ExclamationCircleFilled, FileTextOutlined, ReadOutlined, RobotOutlined, RocketOutlined,
  ScheduleOutlined, StarFilled, TeamOutlined,
} from '@ant-design/icons'
import { useEffect, useState, type ReactNode } from 'react'
import { api, userName } from './api'

type RegistrationContext = {
  fullName?: string
  currentCredits?: number
  period?: { maxCredits?: number | null } | null
}

const SAMPLE_RESULTS = [
  { course: 'Lập trình hướng đối tượng', credits: 3, score10: '8.5', score4: '3.5' },
  { course: 'Cơ sở dữ liệu', credits: 3, score10: '8.8', score4: '3.5' },
  { course: 'Trí tuệ nhân tạo', credits: 3, score10: '9.0', score4: '4.0' },
  { course: 'Mạng máy tính', credits: 3, score10: '7.5', score4: '3.0' },
  { course: 'Kỹ năng mềm', credits: 2, score10: '8.7', score4: '3.5' },
]

const SAMPLE_SCHEDULE = [
  { time: '07:30 – 09:10', course: 'Lập trình hướng đối tượng', room: 'P. A2.101', color: 'bg-blue-500' },
  { time: '09:20 – 11:00', course: 'Cơ sở dữ liệu', room: 'P. B1.203', color: 'bg-emerald-500' },
  { time: '13:30 – 15:10', course: 'Trí tuệ nhân tạo', room: 'P. A3.305', color: 'bg-violet-500' },
  { time: '15:20 – 17:00', course: 'Mạng máy tính', room: 'P. B1.201', color: 'bg-orange-400' },
]

const SAMPLE_NOTICES = [
  { title: 'Thông báo đăng ký học phần HK2', text: 'Thời gian đăng ký từ ngày 15/12 đến 21/12/2026', time: '2 giờ trước', color: 'bg-blue-500' },
  { title: 'Lịch thi cuối kỳ', text: 'Vui lòng xem lịch thi trên hệ thống', time: '1 ngày trước', color: 'bg-violet-500' },
  { title: 'Kết quả rèn luyện học kỳ 1', text: 'Đã có kết quả rèn luyện', time: '2 ngày trước', color: 'bg-emerald-500' },
]

function SectionTitle({ icon, children, action }: { icon: ReactNode; children: ReactNode; action?: string }) {
  return (
    <div className="mb-3 flex items-center justify-between gap-3">
      <h2 className="m-0 flex items-center gap-2 text-base font-bold text-[#10265f]">{icon}{children}</h2>
      {action && <span className="flex items-center gap-1 text-xs font-semibold text-blue-600">{action} <ArrowRightOutlined /></span>}
    </div>
  )
}

function MetricCard({ icon, color, label, value, suffix, progress, footer, footerColor = 'text-emerald-600' }: {
  icon: ReactNode; color: string; label: string; value: string; suffix?: string; progress?: number; footer: ReactNode; footerColor?: string
}) {
  return (
    <div className="rounded-2xl border border-blue-100 bg-white p-4 shadow-[0_4px_18px_rgba(37,99,235,0.08)]">
      <div className="flex items-center gap-3">
        <span className={`grid size-14 shrink-0 place-items-center rounded-full bg-gradient-to-br ${color} text-2xl text-white shadow-sm`}>{icon}</span>
        <div className="min-w-0 flex-1">
          <p className="m-0 text-xs font-semibold text-slate-500">{label}</p>
          <p className="m-0 mt-1 text-2xl font-bold tracking-tight text-[#10265f]">{value} {suffix && <span className="text-sm font-medium text-slate-500">{suffix}</span>}</p>
        </div>
      </div>
      {progress !== undefined && (
        <div className="mt-3 flex items-center gap-2">
          <div className="h-2 flex-1 overflow-hidden rounded-full bg-slate-100"><div className="h-full rounded-full bg-blue-500" style={{ width: `${progress}%` }} /></div>
          <span className="text-xs font-bold text-[#10265f]">{progress}%</span>
        </div>
      )}
      <p className={`mb-0 mt-2 text-xs font-semibold ${footerColor}`}>{footer}</p>
    </div>
  )
}

function StudentWelcomeIllustration() {
  return (
    <div aria-hidden="true" className="pointer-events-none absolute inset-y-0 right-0 hidden w-[43%] min-w-[280px] overflow-hidden sm:block">
      <CloudOutlined className="absolute right-8 top-5 text-4xl text-white/80" />
      <CloudOutlined className="absolute right-44 top-12 text-2xl text-white/70" />
      <div className="absolute -right-20 -top-32 size-[390px] rounded-full bg-white/55 blur-2xl" />
      <div className="absolute bottom-0 right-8 h-28 w-56 rounded-[2rem] border border-white/80 bg-white/45 shadow-[0_18px_45px_rgba(37,99,235,0.16)] backdrop-blur-sm">
        <div className="absolute -left-5 -top-7 grid size-20 rotate-[-10deg] place-items-center rounded-2xl bg-gradient-to-br from-blue-500 to-indigo-700 text-4xl text-white shadow-lg">
          <ReadOutlined />
        </div>
        <BankOutlined className="absolute bottom-5 right-7 text-6xl text-blue-700/25" />
        <RocketOutlined className="absolute bottom-7 right-20 rotate-[-18deg] text-3xl text-violet-500" />
        <StarFilled className="absolute left-20 top-7 text-sm text-amber-400" />
        <StarFilled className="absolute right-10 top-10 text-xs text-blue-400" />
        <span className="absolute bottom-3 left-6 rounded-full bg-blue-600/10 px-3 py-1 text-[10px] font-bold uppercase tracking-[0.18em] text-blue-700">Học tập · Phát triển</span>
      </div>
      <div className="absolute bottom-5 right-80 hidden gap-2 xl:flex">
        {[0, 1, 2].map((item) => <span key={item} className="size-2 rounded-full bg-blue-500/45" />)}
      </div>
    </div>
  )
}

export function StudentDashboard() {
  const [context, setContext] = useState<RegistrationContext | null>()

  useEffect(() => {
    void api<RegistrationContext>('/me/registration-context').then(setContext).catch(() => setContext(null))
  }, [])

  const name = context?.fullName || userName() || 'bạn'
  const registeredCredits = context?.currentCredits ?? 16
  const creditLimit = context?.period?.maxCredits ?? 18
  const loadingContext = context === undefined
  const usingSample = context === null
  const creditProgress = creditLimit > 0 ? Math.min(100, Math.round((registeredCredits / creditLimit) * 100)) : 0

  return (
    <div className="student-dashboard space-y-4">
      <section className="student-welcome relative min-h-[150px] overflow-hidden rounded-2xl border border-blue-100 bg-gradient-to-r from-blue-50 via-sky-50 to-indigo-100 px-6 py-6 text-[#10265f] shadow-[0_8px_24px_rgba(37,99,235,0.1)] md:min-h-[170px] md:px-8">
        <div className="relative z-10 max-w-2xl">
          <p className="mb-1 text-sm font-semibold uppercase tracking-[0.16em] text-blue-700/75">Cổng sinh viên</p>
          <h1 className="m-0 text-2xl font-bold tracking-tight sm:text-3xl">Xin chào, {name}!</h1>
          <p className="mb-0 mt-2 text-sm font-medium text-[#183568] sm:text-base">Chúc bạn có một học kỳ học tập hiệu quả cùng SAMS AI!</p>
        </div>
        <StudentWelcomeIllustration />
        <div className="absolute bottom-4 left-8 flex gap-1.5 sm:left-12" aria-hidden="true">
          {[0, 1, 2, 3].map((item) => <span key={item} className="size-1.5 rounded-full bg-blue-400/45" />)}
        </div>
        <div className="absolute bottom-0 right-8 hidden rounded-full bg-white/75 px-3 py-1.5 text-[11px] font-semibold text-blue-700 sm:block">
          {loadingContext ? 'Đang tải dữ liệu đăng ký' : usingSample ? 'Dữ liệu minh họa cho giao diện' : 'Đã đồng bộ thông tin đăng ký'}
        </div>
      </section>

      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <MetricCard icon={<TeamOutlined />} color="from-blue-500 to-indigo-500" label="Tổng số tín chỉ đã đăng ký"
          value={String(registeredCredits)} suffix={`/ ${creditLimit} TC`} progress={creditProgress}
          footer={loadingContext ? 'Đang tải dữ liệu' : usingSample ? 'Dữ liệu minh họa' : 'Đang đồng bộ từ hệ thống'} footerColor={usingSample ? 'text-slate-400' : 'text-emerald-600'} />
        <MetricCard icon={<BookOutlined />} color="from-emerald-400 to-teal-500" label="Điểm trung bình tích lũy"
          value="3.42" suffix="/ 4.0" footer={<><span className="mr-1">▲</span> +0.12 so kỳ trước · Minh họa</>} />
        <MetricCard icon={<CalendarOutlined />} color="from-violet-400 to-purple-600" label="Lịch học tuần này"
          value="4" suffix="/ 5 buổi" progress={80} footer="Dữ liệu minh họa" footerColor="text-slate-400" />
        <MetricCard icon={<ExclamationCircleFilled />} color="from-orange-300 to-amber-500" label="Cảnh báo học vụ"
          value="0" footer={<><CheckCircleFilled className="mr-1" /> Không có cảnh báo · Minh họa</>} />
      </div>

      <div className="grid gap-4 xl:grid-cols-[1.15fr_1fr_0.82fr]">
        <section className="rounded-2xl border border-blue-100 bg-white p-5 shadow-sm">
          <SectionTitle icon={<BarChartIcon />} action="Học kỳ 1 năm học 2026 – 2027">Kết quả học tập gần đây</SectionTitle>
          <div className="overflow-x-auto">
            <table className="w-full min-w-[500px] border-collapse text-sm">
              <thead><tr className="bg-blue-50 text-left text-xs font-semibold text-[#183568]"><th className="px-3 py-2">Học phần</th><th className="px-3 py-2 text-center">Tín chỉ</th><th className="px-3 py-2 text-center">Điểm hệ 10</th><th className="px-3 py-2 text-center">Điểm hệ 4</th></tr></thead>
              <tbody>{SAMPLE_RESULTS.map((item) => <tr key={item.course} className="border-b border-slate-100 last:border-0"><td className="px-3 py-2.5 font-medium text-[#183568]">{item.course}</td><td className="px-3 py-2.5 text-center">{item.credits}</td><td className="px-3 py-2.5 text-center">{item.score10}</td><td className="px-3 py-2.5 text-center">{item.score4}</td></tr>)}</tbody>
            </table>
          </div>
          <p className="mb-0 mt-3 text-right text-[11px] text-slate-400">Dữ liệu minh họa, chờ kết nối API kết quả học tập</p>
        </section>

        <section className="rounded-2xl border border-blue-100 bg-white p-5 shadow-sm">
          <SectionTitle icon={<ScheduleOutlined className="text-blue-600" />} action="Xem lịch đầy đủ">Thời khóa biểu tuần này</SectionTitle>
          <div className="mb-4 flex gap-1 overflow-x-auto pb-1">
            {['Thứ 2', 'Thứ 3', 'Thứ 4', 'Thứ 5', 'Thứ 6', 'Thứ 7', 'CN'].map((day, index) => <span key={day} className={`whitespace-nowrap rounded-full px-3 py-1.5 text-xs font-semibold ${index === 0 ? 'bg-blue-600 text-white' : 'bg-slate-100 text-[#183568]'}`}>{day}</span>)}
          </div>
          <div className="space-y-1">{SAMPLE_SCHEDULE.map((item) => <div key={item.time} className="grid grid-cols-[92px_10px_1fr] items-center gap-2 border-b border-slate-100 py-2 last:border-0"><span className="text-xs font-semibold text-[#183568]">{item.time}</span><span className={`size-2.5 rounded-full ${item.color}`} /><span className="min-w-0"><strong className="block truncate text-sm text-[#183568]">{item.course}</strong><small className="text-xs text-slate-500">{item.room}</small></span></div>)}</div>
          <p className="mb-0 mt-2 text-right text-[11px] text-slate-400">Dữ liệu minh họa, chờ kết nối lịch cá nhân</p>
        </section>

        <section className="rounded-2xl border border-blue-100 bg-white p-5 shadow-sm">
          <SectionTitle icon={<BellOutlined className="text-blue-600" />} action="Xem tất cả">Thông báo mới nhất</SectionTitle>
          <div className="divide-y divide-slate-100">{SAMPLE_NOTICES.map((item) => <div key={item.title} className="flex gap-3 py-3 first:pt-0 last:pb-0"><span className={`mt-1.5 size-2.5 shrink-0 rounded-full ${item.color}`} /><div className="min-w-0"><strong className="block text-sm text-[#183568]">{item.title}</strong><p className="mb-1 mt-1 text-xs leading-5 text-slate-500">{item.text}</p><small className="text-[11px] text-slate-400">{item.time}</small></div><ArrowRightOutlined className="mt-1 text-xs text-slate-400" /></div>)}</div>
          <p className="mb-0 mt-3 text-right text-[11px] text-slate-400">Dữ liệu minh họa, chờ kết nối API thông báo</p>
        </section>
      </div>

      <div className="grid gap-4 xl:grid-cols-[1fr_1.15fr_0.9fr]">
        <section className="rounded-2xl border border-blue-100 bg-white p-5 shadow-sm">
          <SectionTitle icon={<ReadOutlined className="text-blue-600" />} action="Xem chi tiết">Tiến độ học tập</SectionTitle>
          <div className="flex items-center gap-5">
            <div className="grid size-32 shrink-0 place-items-center rounded-full bg-[conic-gradient(#10b981_0_92%,#dbeafe_92%_100%)] p-3"><div className="grid size-full place-items-center rounded-full bg-white text-2xl font-bold text-[#10265f]">92%</div></div>
            <div className="min-w-0 flex-1 space-y-3 text-xs"><ProgressLine label="Hoàn thành chương trình" value="92%" percent={92} color="bg-blue-500" /><ProgressLine label="Tích lũy tín chỉ" value="78 / 90 TC" percent={87} color="bg-sky-400" /><ProgressLine label="ĐTB tích lũy" value="3.42 / 4.0" percent={86} color="bg-emerald-500" /></div>
          </div>
          <p className="mb-0 mt-3 text-right text-[11px] text-slate-400">Dữ liệu minh họa, chờ kết nối API tiến độ</p>
        </section>

        <section className="rounded-2xl border border-blue-100 bg-white p-5 shadow-sm">
          <SectionTitle icon={<CheckCircleFilled className="text-amber-500" />}>Các chức năng thường dùng</SectionTitle>
          <div className="grid grid-cols-2 gap-3 sm:grid-cols-4">
            {[{ icon: <CalendarOutlined />, label: 'Đăng ký học phần', href: '#my-registration' }, { icon: <ClockCircleOutlined />, label: 'Xem thời khóa biểu', href: '#student-timetable' }, { icon: <FileTextOutlined />, label: 'Xem kết quả học tập', href: '#student-results' }, { icon: <RobotOutlined />, label: 'Trợ lý tư vấn học tập AI', href: '#student-learning' }].map((item) => <a key={item.label} href={item.href} className="rounded-xl border border-blue-100 bg-blue-50/60 p-3 text-center text-inherit no-underline transition hover:-translate-y-0.5 hover:bg-blue-100"><span className="text-2xl text-blue-600">{item.icon}</span><strong className="mt-2 block text-xs leading-5 text-[#183568]">{item.label}</strong></a>)}
          </div>
        </section>

        <section className="relative overflow-hidden rounded-2xl bg-gradient-to-br from-indigo-700 via-blue-600 to-cyan-500 p-6 text-white shadow-sm">
          <div className="relative z-10 max-w-xs"><p className="m-0 text-2xl font-bold">SAMS AI</p><p className="mt-2 text-lg font-semibold leading-7">Đồng hành cùng bạn trên hành trình học tập!</p><a href="#student-learning" className="mt-5 inline-flex items-center gap-2 rounded-full bg-white px-4 py-2 text-sm font-semibold text-blue-700 no-underline shadow-sm">Khám phá ngay <ArrowRightOutlined /></a></div>
          <RobotOutlined className="absolute -bottom-5 -right-3 text-8xl text-white/20" />
        </section>
      </div>
    </div>
  )
}

function ProgressLine({ label, value, percent, color }: { label: string; value: string; percent: number; color: string }) {
  return <div><div className="mb-1 flex items-center justify-between gap-2 font-semibold text-[#183568]"><span className="truncate">{label}</span><span>{value}</span></div><div className="h-2 overflow-hidden rounded-full bg-slate-100"><div className={`h-full rounded-full ${color}`} style={{ width: `${percent}%` }} /></div></div>
}

function BarChartIcon() {
  return <span className="inline-flex items-end gap-0.5 text-blue-600" aria-hidden>{[10, 17, 13].map((height, index) => <i key={index} className="inline-block w-1 rounded-t-sm bg-current" style={{ height }} />)}</span>
}

export function StudentSectionPage({ title, icon, description }: { title: string; icon: ReactNode; description: string }) {
  return <div className="rounded-2xl border border-blue-100 bg-white p-6 shadow-sm"><div className="flex items-center gap-3 text-[#10265f]"><span className="text-2xl text-blue-600">{icon}</span><h2 className="m-0 text-xl font-bold">{title}</h2></div><AlertOutlined className="mt-10 block text-5xl text-blue-200" /><p className="mt-4 max-w-xl text-slate-600">{description}</p><p className="mt-6 text-xs text-slate-400">Màn hình đang chờ kết nối dữ liệu nghiệp vụ tương ứng.</p></div>
}
