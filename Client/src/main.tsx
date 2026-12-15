import {
  AlertOutlined, ApartmentOutlined, ArrowRightOutlined, BankOutlined, BellOutlined, BookOutlined, CalendarOutlined, CheckCircleOutlined,
  ClockCircleOutlined, ClusterOutlined, DatabaseOutlined, FileTextOutlined, FormOutlined, HomeOutlined,
  LogoutOutlined, MenuOutlined, ProfileOutlined, ReadOutlined, RobotOutlined, SafetyCertificateOutlined, ScheduleOutlined,
  SearchOutlined, SettingOutlined, SolutionOutlined, TeamOutlined, UserAddOutlined, UserOutlined,
} from '@ant-design/icons'
import { Avatar, Badge, Button, ConfigProvider, Drawer, Dropdown, Grid, Input, Layout, Menu, Select, Spin } from 'antd'
import { type ReactNode, StrictMode, useCallback, useEffect, useMemo, useState } from 'react'
import { createRoot } from 'react-dom/client'
import { Courses, Curriculums } from './Academic'
import AcademicStaffDashboard from './AcademicStaffDashboard'
import { Accounts, Roles, useRun } from './Accounts'
import { api, can, logout, refresh, userName } from './api'
import Catalog, { CATALOGS } from './Catalog'
import { Rooms } from './Facilities'
import './index.css'
import Login from './Login'
import { Lecturers, Students } from './People'
import { Sections, TeachingPlans } from './Planning'
import { MyRegistration, RegistrationManagement, SectionResults } from './Registration'
import { StudentDashboard, StudentSectionPage } from './StudentDashboard'
import { Periods, Timetables } from './Timetables'

const NAVY = '#10265f'
const DEEP = '#0b1b46'
const ACTIVE = '#ff7a45'
const FONT = "'Be Vietnam Pro', system-ui, sans-serif"

type Page = { key: string; label: string; icon: ReactNode; element: ReactNode; allowed?: () => boolean }
type Group = { key: string; label: string; icon: ReactNode; pages: Page[] }

const STAFF_PERMISSIONS = ['org.write', 'curriculum.write', 'people.read', 'people.write', 'facility.write', 'planning.write', 'registration.write', 'timetable.write', 'timetable.approve']

const isStaffAccount = () => STAFF_PERMISSIONS.some(can)

const catalog = (path: string, icon: ReactNode): Page => {
  const config = CATALOGS.find((c) => c.path === path)!
  return { key: path, label: config.label, icon, element: <Catalog config={config} /> }
}

const GROUPS: Group[] = [
  { key: 'catalogs', label: 'Danh mục', icon: <DatabaseOutlined />, pages: [
    catalog('departments', <ApartmentOutlined />), catalog('majors', <ClusterOutlined />), catalog('education-levels', <ProfileOutlined />),
    catalog('training-types', <ProfileOutlined />), catalog('delivery-modes', <ProfileOutlined />), catalog('cohorts', <TeamOutlined />),
    catalog('semesters', <CalendarOutlined />), catalog('room-types', <BankOutlined />), catalog('classes', <TeamOutlined />),
  ] },
  { key: 'training', label: 'Đào tạo', icon: <ReadOutlined />, pages: [
    { key: 'courses', label: 'Học phần', icon: <BookOutlined />, element: <Courses /> },
    { key: 'curriculums', label: 'Chương trình đào tạo', icon: <FormOutlined />, element: <Curriculums /> },
    { key: 'plans', label: 'Kế hoạch giảng dạy', icon: <ScheduleOutlined />, element: <TeachingPlans /> },
    { key: 'sections', label: 'Lớp học phần', icon: <ProfileOutlined />, element: <Sections /> },
  ] },
  { key: 'timetable', label: 'Thời khóa biểu', icon: <ScheduleOutlined />, pages: [
    { key: 'timetables', label: 'Thời khóa biểu', icon: <ScheduleOutlined />, element: <Timetables /> },
    { key: 'periods', label: 'Khung giờ học', icon: <ClockCircleOutlined />, element: <Periods /> },
  ] },
  { key: 'registration', label: 'Đăng ký học phần', icon: <FormOutlined />, pages: [
    { key: 'my-registration', label: 'Đăng ký học phần', icon: <CheckCircleOutlined />, element: <MyRegistration />, allowed: () => !can('users.manage') && !can('registration.write') },
    { key: 'registration-management', label: 'Đợt & Danh sách đăng ký', icon: <FormOutlined />, element: <RegistrationManagement />, allowed: () => can('registration.write') },
    { key: 'section-results', label: 'Kết quả học phần', icon: <FileTextOutlined />, element: <SectionResults />, allowed: () => can('registration.write') },
  ] },
  { key: 'facilities', label: 'Phòng học', icon: <BankOutlined />, pages: [{ key: 'rooms', label: 'Phòng học', icon: <BankOutlined />, element: <Rooms /> }] },
  { key: 'people', label: 'Con người', icon: <TeamOutlined />, pages: [
    { key: 'students', label: 'Người học', icon: <TeamOutlined />, element: <Students />, allowed: () => can('people.read') },
    { key: 'lecturers', label: 'Giảng viên', icon: <SolutionOutlined />, element: <Lecturers />, allowed: () => can('people.read') },
  ] },
  { key: 'system', label: 'Hệ thống', icon: <SettingOutlined />, pages: [
    { key: 'users', label: 'Tài khoản', icon: <UserOutlined />, element: <Accounts />, allowed: () => can('users.manage') },
    { key: 'roles', label: 'Vai trò', icon: <SafetyCertificateOutlined />, element: <Roles />, allowed: () => can('users.manage') },
  ] },
]

const STUDENT_GROUPS: Group[] = [
  { key: 'student-learning', label: 'Học tập', icon: <ReadOutlined />, pages: [{ key: 'student-learning', label: 'Học tập', icon: <ReadOutlined />, element: <StudentSectionPage title="Học tập" icon={<ReadOutlined />} description="Theo dõi chương trình đào tạo, tiến độ học tập và các nội dung hỗ trợ học tập của bạn." /> }] },
  { key: 'student-registration', label: 'Đăng ký học phần', icon: <CheckCircleOutlined />, pages: [{ key: 'my-registration', label: 'Đăng ký học phần', icon: <CheckCircleOutlined />, element: <MyRegistration /> }] },
  { key: 'student-timetable', label: 'Thời khóa biểu', icon: <ScheduleOutlined />, pages: [{ key: 'student-timetable', label: 'Thời khóa biểu', icon: <ScheduleOutlined />, element: <StudentSectionPage title="Thời khóa biểu" icon={<ScheduleOutlined />} description="Xem thời khóa biểu tuần, phòng học và lịch học cá nhân sau khi dữ liệu lịch được công bố." /> }] },
  { key: 'student-results', label: 'Kết quả học tập', icon: <FileTextOutlined />, pages: [{ key: 'student-results', label: 'Kết quả học tập', icon: <FileTextOutlined />, element: <StudentSectionPage title="Kết quả học tập" icon={<FileTextOutlined />} description="Tra cứu điểm học phần, điểm trung bình tích lũy và kết quả các học kỳ." /> }] },
  { key: 'student-alerts', label: 'Cảnh báo học vụ', icon: <AlertOutlined />, pages: [{ key: 'student-alerts', label: 'Cảnh báo học vụ', icon: <AlertOutlined />, element: <StudentSectionPage title="Cảnh báo học vụ" icon={<AlertOutlined />} description="Theo dõi cảnh báo về tiến độ, tín chỉ, điều kiện học tập và các việc cần xử lý." /> }] },
]

type CountResponse = { total: number }
type DashboardMetrics = { students: number | null; lecturers: number | null; courses: number | null; sections: number | null }

const DASHBOARD_SAMPLE_BARS = [8200, 9100, 10500, 12840]
const DASHBOARD_SAMPLE_EVENTS = [
  { date: '15/12/2026 08:00', title: 'Đăng ký học phần học kỳ mới', type: 'Đào tạo', tone: 'blue' },
  { date: '17/12/2026 14:00', title: 'Hội thảo: Ứng dụng AI trong giáo dục', type: 'Sự kiện', tone: 'purple' },
  { date: '20/12/2026 09:00', title: 'Họp Hội đồng Tư vấn học tập', type: 'Họp hành', tone: 'green' },
]

function AdminDashboard() {
  const { run, holder } = useRun()
  const [metrics, setMetrics] = useState<DashboardMetrics>({ students: null, lecturers: null, courses: null, sections: null })

  const load = useCallback(() => run(async () => {
    const count = (path: string, enabled = true) => enabled
      ? api<CountResponse>(`${path}?page=1&pageSize=1`).then((data) => data.total).catch(() => null)
      : Promise.resolve(null)
    const [students, lecturers, courses, sections] = await Promise.all([
      count('/students', can('people.read')),
      count('/lecturers', can('people.read')),
      count('/courses'),
      count('/course-sections'),
    ])
    setMetrics({ students, lecturers, courses, sections })
  }), [run])

  useEffect(() => { void load() }, [load])

  const formatMetric = (value: number | null) => value === null ? '—' : value.toLocaleString('vi-VN')
  const stats = [
    { label: 'Tổng số người học', value: formatMetric(metrics.students), icon: <TeamOutlined />, color: 'from-blue-500 to-indigo-500', tone: 'text-blue-600' },
    { label: 'Tổng số giảng viên', value: formatMetric(metrics.lecturers), icon: <SolutionOutlined />, color: 'from-violet-500 to-purple-500', tone: 'text-violet-600' },
    { label: 'Tổng số học phần', value: formatMetric(metrics.courses), icon: <BookOutlined />, color: 'from-emerald-400 to-teal-500', tone: 'text-emerald-600' },
    { label: 'Lớp học phần', value: formatMetric(metrics.sections), icon: <CalendarOutlined />, color: 'from-orange-400 to-amber-500', tone: 'text-orange-600' },
  ]

  return (
    <div className="space-y-4">
      {holder}
      <section className="relative overflow-hidden rounded-2xl bg-gradient-to-r from-[#dce9ff] via-[#e9f1ff] to-[#cfe1ff] px-5 py-6 text-[#10265f] shadow-sm sm:px-7">
        <div className="relative z-10 max-w-3xl">
          <p className="mb-1 text-sm font-semibold uppercase tracking-[0.16em] text-blue-700/80">Bảng điều khiển quản trị</p>
          <h2 className="m-0 text-2xl font-bold tracking-tight sm:text-3xl">Chào mừng đến với SAMS AI!</h2>
          <p className="mb-0 mt-2 max-w-2xl text-sm leading-6 text-[#183568] sm:text-base">Hệ thống quản lý đào tạo thông minh, đồng hành cùng nhà trường trong công tác quản lý và phát triển đào tạo.</p>
        </div>
        <div className="absolute -right-8 -top-16 size-56 rounded-full bg-white/30 blur-2xl" />
        <div className="absolute bottom-0 right-5 hidden items-center gap-2 rounded-full bg-white/85 px-4 py-2 text-sm font-semibold text-[#17428f] shadow-sm sm:flex">
          <BankOutlined /> Quản lý đào tạo
        </div>
      </section>

      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        {stats.map((stat) => (
          <div key={stat.label} className="rounded-2xl border border-slate-200 bg-white p-4 shadow-sm transition hover:-translate-y-0.5 hover:shadow-md">
            <div className="flex items-center gap-3">
              <span className={`grid size-14 shrink-0 place-items-center rounded-full bg-gradient-to-br ${stat.color} text-2xl text-white shadow-sm`}>{stat.icon}</span>
              <div className="min-w-0">
                <p className="m-0 truncate text-sm text-slate-500">{stat.label}</p>
                <p className="m-0 mt-1 text-2xl font-bold tracking-tight text-[#10265f]">{stat.value}</p>
              </div>
            </div>
            <p className={`mb-0 mt-3 text-xs font-semibold ${stat.tone}`}><CheckCircleOutlined /> {metrics[stat.label === 'Tổng số người học' ? 'students' : stat.label === 'Tổng số giảng viên' ? 'lecturers' : stat.label === 'Tổng số học phần' ? 'courses' : 'sections'] === null ? 'Chưa có dữ liệu' : 'Đã đồng bộ từ hệ thống'}</p>
          </div>
        ))}
      </div>

      <div className="grid gap-4 xl:grid-cols-[1.4fr_1fr_0.9fr]">
        <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-start justify-between gap-3">
            <div>
              <h3 className="m-0 flex items-center gap-2 text-base font-bold text-[#10265f]"><BarChartIcon /> Thống kê tuyển sinh & đào tạo</h3>
              <p className="mb-0 mt-1 text-xs text-slate-500">Tổng số người học theo các học kỳ</p>
            </div>
            <span className="rounded-full border border-slate-200 px-3 py-1 text-xs font-semibold text-slate-600">Tổng quan</span>
          </div>
          <div className="mt-5 flex h-56 items-end gap-3 border-b border-l border-slate-200 px-3 pb-0 pt-4 sm:gap-6">
            {DASHBOARD_SAMPLE_BARS.map((value, index) => (
              <div key={value} className="flex h-full flex-1 flex-col items-center justify-end gap-2">
                <span className="text-xs font-bold text-[#183568]">{value.toLocaleString('vi-VN')}</span>
                <div className="w-full max-w-14 rounded-t-lg bg-gradient-to-t from-blue-600 to-blue-400 shadow-sm" style={{ height: `${Math.round(value / 12840 * 72)}%` }} />
                <span className="whitespace-nowrap text-[10px] text-slate-500">HK{index % 2 + 1} {2025 + Math.floor(index / 2)}</span>
              </div>
            ))}
          </div>
          <p className="mb-0 mt-3 text-right text-[11px] text-slate-400">Biểu đồ minh họa, chờ kết nối báo cáo theo học kỳ</p>
        </section>

        <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between gap-2">
            <h3 className="m-0 flex items-center gap-2 text-base font-bold text-[#10265f]"><RobotOutlined className="text-blue-600" /> Tính năng AI nổi bật</h3>
            <span className="text-xs font-semibold text-blue-600">Khám phá</span>
          </div>
          <div className="mt-4 grid gap-3 sm:grid-cols-2 xl:grid-cols-1 2xl:grid-cols-2">
            {[
              { icon: <ScheduleOutlined />, title: 'Tối ưu thời khóa biểu', text: 'Xếp lịch thông minh', href: '#timetables', tone: 'text-blue-600' },
              { icon: <BookOutlined />, title: 'Gợi ý học tập', text: 'Hỗ trợ lộ trình đào tạo', href: '#courses', tone: 'text-emerald-600' },
              { icon: <FileTextOutlined />, title: 'Trợ lý tư vấn', text: 'Tra cứu thông tin đào tạo', href: '#home', tone: 'text-violet-600' },
              { icon: <BarChartIcon />, title: 'Phân tích dữ liệu', text: 'Báo cáo thông minh', href: '#home', tone: 'text-blue-600' },
            ].map((feature) => (
              <a key={feature.title} href={feature.href} className="group rounded-xl bg-slate-50 p-3 text-inherit no-underline transition hover:bg-blue-50">
                <span className={`text-xl ${feature.tone}`}>{feature.icon}</span>
                <strong className="mt-2 block text-sm text-[#10265f]">{feature.title}</strong>
                <span className="mt-1 block text-xs text-slate-500">{feature.text}</span>
                <ArrowRightOutlined className="float-right text-xs text-blue-500 transition group-hover:translate-x-1" />
              </a>
            ))}
          </div>
        </section>

        <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between gap-2">
            <h3 className="m-0 flex items-center gap-2 text-base font-bold text-[#10265f]"><CalendarOutlined className="text-blue-600" /> Sự kiện sắp tới</h3>
          </div>
          <p className="mb-0 mt-1 text-[11px] text-slate-400">Dữ liệu minh họa, chờ kết nối API sự kiện</p>
          <div className="mt-3 space-y-0">
            {DASHBOARD_SAMPLE_EVENTS.map((event) => (
              <div key={event.title} className="relative border-l-2 border-blue-200 py-3 pl-4 first:pt-1 last:pb-1">
                <span className="absolute -left-[7px] top-4 size-3 rounded-full border-2 border-white bg-blue-500 shadow-sm first:top-2" />
                <p className="m-0 text-[11px] text-slate-500">{event.date}</p>
                <p className="m-0 mt-1 text-sm font-semibold leading-5 text-[#10265f]">{event.title}</p>
                <span className={`mt-2 inline-block rounded-full px-2 py-0.5 text-[10px] font-semibold ${event.tone === 'blue' ? 'bg-blue-50 text-blue-700' : event.tone === 'purple' ? 'bg-violet-50 text-violet-700' : 'bg-emerald-50 text-emerald-700'}`}>{event.type}</span>
              </div>
            ))}
          </div>
        </section>
      </div>

      <div className="grid gap-4 xl:grid-cols-[1.4fr_0.9fr]">
        <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between gap-2">
            <h3 className="m-0 flex items-center gap-2 text-base font-bold text-[#10265f]"><ClockCircleOutlined className="text-blue-600" /> Hoạt động gần đây</h3>
          </div>
          <p className="mb-0 mt-1 text-[11px] text-slate-400">Dữ liệu minh họa, chờ kết nối API hoạt động</p>
          <div className="mt-3 divide-y divide-slate-100">
            {[
              { icon: <UserAddOutlined />, title: 'Thêm mới người học', detail: 'Hồ sơ người học', time: 'Hôm nay 13:45' },
              { icon: <CalendarOutlined />, title: 'Cập nhật lịch học', detail: 'Thời khóa biểu học kỳ', time: 'Hôm nay 12:30' },
              { icon: <FileTextOutlined />, title: 'Xuất báo cáo', detail: 'Báo cáo thống kê đào tạo', time: 'Hôm nay 11:20' },
              { icon: <SettingOutlined />, title: 'Cập nhật cấu hình hệ thống', detail: 'Cấu hình hệ thống', time: 'Hôm nay 10:15' },
            ].map((item) => (
              <div key={item.title} className="grid grid-cols-[auto_1fr_auto] items-center gap-3 py-3 text-sm">
                <span className="text-blue-600">{item.icon}</span><span><strong className="font-semibold text-[#183568]">{item.title}</strong><span className="ml-2 hidden text-slate-500 sm:inline">{item.detail}</span></span><span className="text-xs text-slate-500">{item.time}</span>
              </div>
            ))}
          </div>
        </section>
        <section className="relative overflow-hidden rounded-2xl bg-gradient-to-br from-indigo-700 via-blue-600 to-cyan-500 p-6 text-white shadow-sm">
          <div className="relative z-10 max-w-sm">
            <p className="m-0 text-2xl font-bold">SAMS AI</p>
            <p className="mt-2 text-lg font-semibold">Cùng bạn kiến tạo một môi trường đào tạo thông minh hơn!</p>
            <a href="#timetables" className="mt-5 inline-flex items-center gap-2 rounded-full bg-white px-4 py-2 text-sm font-semibold text-blue-700 no-underline shadow-sm">Khám phá ngay <ArrowRightOutlined /></a>
          </div>
          <div className="absolute -bottom-14 -right-10 size-48 rounded-full border-[22px] border-white/15" />
          <div className="absolute -right-5 top-8 size-24 rounded-full bg-cyan-300/20 blur-xl" />
        </section>
      </div>
    </div>
  )
}

function BarChartIcon() {
  return <span className="inline-flex items-end gap-0.5 text-blue-600" aria-hidden>{[10, 17, 13].map((height, index) => <i key={index} className="inline-block w-1 rounded-t-sm bg-current" style={{ height }} />)}</span>
}

function Home() {
  if (can('users.manage')) return <AdminDashboard />
  if (isStaffAccount()) {
    return <AcademicStaffDashboard />
  }
  return <StudentDashboard />
}

function Sidebar({ groups, current, collapsed, student }: { groups: Group[]; current: string; collapsed: boolean; student: boolean }) {
  const items = [
    { key: 'home', icon: <HomeOutlined />, label: student ? 'Tổng quan' : 'Trang chủ' },
    ...groups.map((g) => g.pages.length === 1
      ? { key: g.pages[0].key, icon: g.icon, label: g.label }
      : { key: `group-${g.key}`, icon: g.icon, label: g.label, children: g.pages.map((p) => ({ key: p.key, icon: p.icon, label: p.label })) }),
  ]
  const open = groups.filter((g) => g.pages.some((p) => p.key === current)).map((g) => `group-${g.key}`)
  return (
    <>
      <div className="flex items-center gap-3 px-5 pb-2 pt-5 text-white">
        <span aria-hidden className="grid size-8 grid-cols-3 gap-0.5 rounded-md bg-white/10 p-1">
          {[1, 0, 1, 0, 1, 0, 1, 1, 0].map((on, i) => <i key={i} className={`rounded-[1px] ${i === 4 ? 'bg-[#f2b134]' : on ? 'bg-white/50' : 'bg-white/10'}`} />)}
        </span>
        {!collapsed && <strong className="text-lg tracking-tight">SAMS AI</strong>}
      </div>
      <Menu theme="dark" mode="inline" inlineCollapsed={collapsed} selectedKeys={[current]} defaultOpenKeys={open}
        items={items} onClick={({ key }) => { location.hash = key }} />
    </>
  )
}

type HeaderSemester = { id: number; name: string; academicYear: string }

function PortalHeader({ name, onMenu, onLogout }: { name: string; onMenu: () => void; onLogout: () => void }) {
  const [semesters, setSemesters] = useState<HeaderSemester[]>([])
  const [academicYear, setAcademicYear] = useState<string>()
  const [semesterId, setSemesterId] = useState<number>()

  useEffect(() => {
    void api<{ items: HeaderSemester[] }>('/semesters?page=1&pageSize=100').then((result) => {
      setSemesters(result.items)
      setAcademicYear(result.items[0]?.academicYear)
      setSemesterId(result.items[0]?.id)
    }).catch(() => {})
  }, [])

  const years = [...new Set(semesters.map((semester) => semester.academicYear))]
  const yearSemesters = semesters.filter((semester) => semester.academicYear === academicYear)

  useEffect(() => {
    if (yearSemesters.length > 0 && !yearSemesters.some((semester) => semester.id === semesterId)) setSemesterId(yearSemesters[0].id)
  }, [semesterId, yearSemesters])

  return (
    <header className="portal-header sticky top-0 z-40 flex min-h-[78px] items-center gap-3 px-4 py-2 text-white shadow-md md:px-6">
      <Button type="text" aria-label="Mở hoặc thu gọn menu" icon={<MenuOutlined className="text-xl !text-white" />} onClick={onMenu} className="shrink-0 !p-1 hover:!bg-white/10" />
      <div className="flex min-w-0 items-center gap-2 border-r border-white/20 pr-3 sm:gap-3 sm:pr-5">
        <span className="portal-brand-mark hidden shrink-0 items-center justify-center sm:flex"><BankOutlined /></span>
        <div className="hidden whitespace-nowrap text-[11px] font-bold leading-4 sm:block md:text-sm md:leading-5">
          <div>PHẦN MỀM QUẢN LÝ</div><div>ĐÀO TẠO SỐ <span className="text-amber-300">SAMS AI</span></div>
        </div>
      </div>
      <div className="hidden min-w-0 items-center gap-2 lg:flex">
        <span className="portal-crest flex shrink-0 items-center justify-center"><BankOutlined /></span>
        <div className="whitespace-nowrap text-sm font-bold leading-5 xl:text-base"><div>SAMS AI</div><div>QUẢN LÝ ĐÀO TẠO</div></div>
      </div>
      <div className="ml-auto flex min-w-0 items-center gap-2 sm:gap-3">
        <Select aria-label="Năm học" value={academicYear} onChange={setAcademicYear} options={years.map((year) => ({ value: year, label: year }))} placeholder="Năm học" className="portal-select hidden w-32 md:block" />
        <Select aria-label="Học kỳ" value={semesterId} onChange={setSemesterId} options={yearSemesters.map((semester) => ({ value: semester.id, label: semester.name }))} placeholder="Học kỳ" className="portal-select hidden w-28 sm:block" />
        <Input aria-label="Tìm kiếm toàn hệ thống" prefix={<SearchOutlined />} placeholder="Tìm kiếm..." className="portal-search hidden !h-10 w-48 !py-0 sm:block lg:w-64" />
        <Badge count={3} size="small"><Button type="text" shape="circle" icon={<BellOutlined className="text-lg !text-white" />} className="hover:!bg-white/10" /></Badge>
        <Dropdown trigger={['click']} menu={{ items: [{ key: 'out', icon: <LogoutOutlined />, label: 'Đăng xuất', onClick: onLogout }] }}>
          <Button type="text" className="!h-auto !p-0 !text-white hover:!bg-white/10">
            <span className="hidden text-right sm:mr-2 sm:inline-flex sm:flex-col"><strong className="text-sm leading-5">{name}</strong><small className="text-[11px] text-white/75">{can('users.manage') ? 'Quản trị hệ thống' : 'Người dùng'}</small></span>
            <Avatar size={38} className="!bg-white !text-[#07847b]">{name[0].toUpperCase()}</Avatar>
          </Button>
        </Dropdown>
      </div>
    </header>
  )
}

function App() {
  const [signedIn, setSignedIn] = useState<boolean>()
  const [collapsed, setCollapsed] = useState(false)
  const [drawer, setDrawer] = useState(false)
  const [hash, setHash] = useState(() => location.hash.slice(1))
  const mobile = !Grid.useBreakpoint().lg

  useEffect(() => { refresh().then(setSignedIn, () => setSignedIn(false)) }, [])
  useEffect(() => {
    const onChange = () => { setHash(location.hash.slice(1)); setDrawer(false) }
    addEventListener('hashchange', onChange)
    return () => removeEventListener('hashchange', onChange)
  }, [])

  const student = signedIn === true && !can('users.manage') && !isStaffAccount()

  // Only the pages the signed-in user may open. The server still checks every call.
  const groups = useMemo(() => (signedIn
    ? student
      ? STUDENT_GROUPS
      : GROUPS.map((g) => ({ ...g, pages: g.pages.filter((p) => p.allowed?.() ?? true) })).filter((g) => g.pages.length > 0)
    : []), [signedIn, student])

  if (signedIn === undefined) return <Spin className="block pt-24" />
  if (!signedIn) return <Login onDone={() => setSignedIn(true)} />

  const page = groups.flatMap((g) => g.pages).find((p) => p.key === hash)
  const current = page?.key ?? 'home'
  const sidebar = <Sidebar groups={groups} current={current} collapsed={!mobile && collapsed} student={student} />
  const name = userName() || 'Người dùng'
  const isHome = current === 'home'

  return (
    <Layout className="portal-app h-screen overflow-hidden">
      <PortalHeader name={name} onMenu={() => mobile ? setDrawer(true) : setCollapsed(!collapsed)} onLogout={() => logout().then(() => setSignedIn(false))} />
      <Layout className="portal-main-layout min-h-0 flex-1 overflow-hidden">
        {mobile
          ? <Drawer open={drawer} onClose={() => setDrawer(false)} placement="left" size={260} closable={false} styles={{ body: { padding: 0, background: NAVY } }}>{sidebar}</Drawer>
          : <Layout.Sider width={250} collapsedWidth={76} collapsed={collapsed} trigger={null} className="portal-sidebar !h-full overflow-y-auto">{sidebar}</Layout.Sider>}
        <Layout className="min-h-0 min-w-0 flex-1 overflow-hidden">
          <Layout.Content className={`portal-content min-h-0 overflow-y-auto ${isHome ? 'p-4 md:p-5' : 'p-4 md:p-6'}`}>
            {!isHome && <h1 className="mb-4 mt-0 text-2xl font-bold tracking-tight text-[#10265f]">{page?.label ?? 'Trang chủ'}</h1>}
            <div className={isHome ? '' : 'rounded-xl border border-gray-200 bg-white p-4 md:p-6'}>
              {page ? <div key={page.key}>{page.element}</div> : <Home />}
            </div>
          </Layout.Content>
        </Layout>
      </Layout>
    </Layout>
  )
}

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <ConfigProvider theme={{
      token: { colorPrimary: '#1e3a8a', borderRadius: 8, fontFamily: FONT, colorBgLayout: '#f7f7f8' },
      components: {
        Layout: { siderBg: NAVY, bodyBg: '#f7f7f8' },
        Menu: {
          darkItemBg: NAVY, darkSubMenuItemBg: DEEP, darkPopupBg: NAVY, darkItemColor: '#dbe3f5',
          darkItemHoverBg: 'rgba(255,255,255,0.08)', darkItemSelectedBg: 'rgba(255,255,255,0.08)', darkItemSelectedColor: ACTIVE,
        },
        Table: { headerBg: NAVY, headerColor: '#ffffff', headerSplitColor: 'rgba(255,255,255,0.2)' },
      },
    }}>
      <App />
    </ConfigProvider>
  </StrictMode>,
)
