type Tokens = { accessToken: string; refreshToken: string }

let access = ''
let refreshing: Promise<boolean> | null = null
// shortcut: refresh token in sessionStorage; move to an HttpOnly cookie before production.
const KEY = 'sams.refresh'

async function send(path: string, method = 'GET', body?: unknown) {
  const res = await fetch(`/api/v1${path}`, {
    method,
    headers: {
      ...(body ? { 'Content-Type': 'application/json' } : {}),
      ...(access ? { Authorization: `Bearer ${access}` } : {}),
    },
    body: body ? JSON.stringify(body) : undefined,
  })
  const json = await res.json().catch(() => null)
  return { status: res.status, json }
}

function keep(tokens: Tokens) {
  access = tokens.accessToken
  sessionStorage.setItem(KEY, tokens.refreshToken)
}

function clear() {
  access = ''
  sessionStorage.removeItem(KEY)
}

// One shared request: the server revokes every session if a refresh token is used twice.
export function refresh(): Promise<boolean> {
  refreshing ??= (async () => {
    const refreshToken = sessionStorage.getItem(KEY)
    if (!refreshToken) return false
    const { json } = await send('/auth/refresh', 'POST', { refreshToken })
    if (json?.success) keep(json.data)
    else clear()
    return !!json?.success
  })().finally(() => { refreshing = null })
  return refreshing
}

export async function api<T>(path: string, method = 'GET', body?: unknown): Promise<T> {
  let r = await send(path, method, body)
  if (r.status === 401 && (await refresh())) r = await send(path, method, body)
  if (r.status === 401) location.reload()
  if (!r.json?.success) {
    const messages: Record<number, string> = { 403: 'Bạn không có quyền thực hiện.', 429: 'Thao tác quá nhanh, thử lại sau.' }
    throw new Error(r.json?.message ?? messages[r.status] ?? 'Không kết nối được máy chủ.')
  }
  return r.json.data as T
}

// UI only: hides tabs the user cannot use. The server checks the real permission on every call.
function claims(): Record<string, unknown> {
  try {
    return JSON.parse(atob(access.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')))
  } catch {
    return {}
  }
}

export function can(permission: string): boolean {
  const claim = claims().permission
  return Array.isArray(claim) ? claim.includes(permission) : claim === permission
}

export const userName = () => String(claims().name ?? '')

export async function login(userName: string, password: string) {
  const { status, json } = await send('/auth/login', 'POST', { userName, password })
  if (!json?.success)
    throw new Error(json?.message ?? (status === 429 ? 'Thử quá nhiều lần, đợi một phút.' : 'Không kết nối được máy chủ.'))
  keep(json.data)
}

export async function logout() {
  const refreshToken = sessionStorage.getItem(KEY)
  if (refreshToken) await send('/auth/logout', 'POST', { refreshToken }).catch(() => {})
  clear()
}
