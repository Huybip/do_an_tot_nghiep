import { Alert, Button, Form, Input } from 'antd'
import { useState } from 'react'
import { login } from './api'

const DAYS = ['T2', 'T3', 'T4', 'T5', 'T6', 'T7']
// [column, first period, periods, highlighted]
const SLOTS = [[1, 2, 2, 0], [2, 5, 3, 0], [3, 1, 2, 0], [3, 4, 2, 1], [4, 3, 3, 0], [5, 2, 2, 0], [5, 6, 2, 0], [6, 1, 3, 0]]

function Timetable() {
  return (
    <div aria-hidden className="hidden md:block">
      <div className="mb-2 grid grid-cols-6 gap-1 text-sm text-white/70">{DAYS.map((d) => <span key={d}>{d}</span>)}</div>
      <div className="grid grid-cols-6 gap-1" style={{ gridTemplateRows: 'repeat(8, 2.5rem)' }}>
        {Array.from({ length: 48 }, (_, i) => (
          <div key={`c${i}`} className="rounded-sm border border-white/10" style={{ gridColumn: (i % 6) + 1, gridRow: Math.floor(i / 6) + 1 }} />
        ))}
        {SLOTS.map(([c, r, n, hot], i) => (
          <div key={i} className={`slot rounded-sm ${hot ? 'bg-[#f2b134]' : 'bg-white/20'}`}
            style={{ gridColumn: c, gridRow: `${r} / span ${n}`, ['--i' as string]: i }} />
        ))}
      </div>
    </div>
  )
}

export default function Login({ onDone }: { onDone: () => void }) {
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  async function submit(v: { userName: string; password: string }) {
    setBusy(true)
    setError('')
    try {
      await login(v.userName, v.password)
      onDone()
    } catch (e) {
      setError((e as Error).message)
    } finally {
      setBusy(false)
    }
  }

  return (
    <main className="grid min-h-screen md:grid-cols-2">
      <section className="flex flex-col justify-between gap-12 bg-[#10265f] p-8 text-white md:p-16">
        <Timetable />
        <div>
          <h1 className="m-0 text-5xl font-bold tracking-tight">SAMS AI</h1>
          <p className="mt-3 max-w-sm text-lg text-white/80">Quản lý đào tạo của nhà trường</p>
        </div>
      </section>
      <section className="flex items-center justify-center p-8">
        <Form layout="vertical" className="w-full max-w-sm" onFinish={submit} requiredMark={false}>
          <h2>Đăng nhập</h2>
          {error && <Alert type="error" title={error} className="mb-4" />}
          <Form.Item name="userName" label="Tên đăng nhập hoặc email" rules={[{ required: true, message: 'Nhập tên đăng nhập' }]}>
            <Input size="large" autoComplete="username" autoFocus />
          </Form.Item>
          <Form.Item name="password" label="Mật khẩu" rules={[{ required: true, message: 'Nhập mật khẩu' }]}>
            <Input.Password size="large" autoComplete="current-password" />
          </Form.Item>
          <Button type="primary" size="large" htmlType="submit" loading={busy} block>Đăng nhập</Button>
        </Form>
      </section>
    </main>
  )
}
