import { Select } from 'antd'
import { useCallback, useEffect, useRef, useState } from 'react'
import { api } from './api'

type Option = { value: number; label: string }

/** Select that searches on the server, so it keeps working past the first 100 records. */
export function RemoteSelect({ path, params, toOption, value, onChange, initial, placeholder, allowClear, disabled }: {
  path: string; params?: Record<string, string>; toOption: (item: any) => Option // eslint-disable-line @typescript-eslint/no-explicit-any
  value?: number; onChange?: (value?: number) => void; initial?: Option; placeholder?: string; allowClear?: boolean; disabled?: boolean
}) {
  const [options, setOptions] = useState<Option[]>(initial ? [initial] : [])
  const timer = useRef<number>(undefined)
  const paramsKey = JSON.stringify(params ?? {})

  const search = useCallback((text: string, immediate = false) => {
    window.clearTimeout(timer.current)
    timer.current = window.setTimeout(async () => {
      try {
        const query = new URLSearchParams({ pageSize: '30', search: text, ...(JSON.parse(paramsKey) as Record<string, string>) })
        const list = await api<{ items: unknown[] }>(`/${path}?${query}`)
        const found = list.items.map(toOption)
        // Keep the option for the current value so its label does not turn into a number.
        setOptions((old) => [...old.filter((o) => o.value === value && !found.some((f) => f.value === o.value)), ...found])
      } catch { /* the field simply shows no suggestions */ }
    }, immediate ? 0 : 250)
  }, [path, paramsKey, toOption, value])

  useEffect(() => { if (!disabled) search('', true) }, [disabled, search])
  return <Select showSearch filterOption={false} onSearch={(t) => search(t)} options={options} value={value} onChange={onChange}
    placeholder={placeholder} allowClear={allowClear} disabled={disabled} notFoundContent="Không tìm thấy" />
}
