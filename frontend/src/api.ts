const API_BASE = import.meta.env.VITE_API_URL || '/api'

function toCamelKey(s: string): string {
  return s.charAt(0).toLowerCase() + s.slice(1)
}

function toPascalKey(s: string): string {
  return s.charAt(0).toUpperCase() + s.slice(1)
}

function transformKeys(obj: unknown, fn: (k: string) => string): unknown {
  if (obj === null || obj === undefined) return obj
  if (typeof obj !== 'object') return obj
  if (Array.isArray(obj)) return obj.map((x) => transformKeys(x, fn))
  if (obj instanceof Date) return obj
  return Object.fromEntries(
    Object.entries(obj).map(([k, v]) => [fn(k), transformKeys(v, fn)])
  )
}

export async function get<T>(url: string): Promise<T> {
  const res = await fetch(`${API_BASE}${url}`)
  const text = await res.text().catch(() => res.statusText)
  if (!res.ok) throw new Error(text || 'API hatası')
  let json: unknown
  try {
    json = text ? JSON.parse(text) : {}
  } catch {
    throw new Error(text || 'Geçersiz yanıt')
  }
  return transformKeys(json, toCamelKey) as T
}

export async function post<T>(url: string, body: Record<string, unknown>): Promise<T> {
  const bodyPascal = transformKeys(body, toPascalKey) as Record<string, unknown>
  const res = await fetch(`${API_BASE}${url}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(bodyPascal),
  })
  if (!res.ok) throw new Error(await res.text().catch(() => res.statusText))
  const json = await res.json()
  return transformKeys(json, toCamelKey) as T
}
