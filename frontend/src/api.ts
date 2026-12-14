// Liten hjälp för anrop till API:t. Skickar med token om man är inloggad.

const TOKEN_KEY = 'token'

export function getToken(): string | null {
  return localStorage.getItem(TOKEN_KEY)
}

export function setToken(token: string | null) {
  if (token) {
    localStorage.setItem(TOKEN_KEY, token)
  } else {
    localStorage.removeItem(TOKEN_KEY)
  }
}

export class ApiError extends Error {
  status: number
  // Fel per fält (från 400). Nyckeln är fältets namn med små bokstäver.
  fieldErrors: Record<string, string>

  constructor(status: number, message: string, fieldErrors: Record<string, string> = {}) {
    super(message)
    this.status = status
    this.fieldErrors = fieldErrors
  }
}

export async function api<T>(path: string, options: RequestInit = {}): Promise<T> {
  const headers = new Headers(options.headers)
  headers.set('Content-Type', 'application/json')
  const token = getToken()
  if (token) {
    headers.set('Authorization', `Bearer ${token}`)
  }

  let response: Response
  try {
    response = await fetch(path, { ...options, headers })
  } catch {
    throw new ApiError(0, 'Kunde inte nå servern. Försök igen.')
  }

  if (!response.ok) {
    let message = 'Något gick fel. Försök igen.'
    const fieldErrors: Record<string, string> = {}
    try {
      const problem = await response.json()
      if (problem.title) {
        message = problem.title
      }
      if (problem.errors) {
        for (const [key, value] of Object.entries(problem.errors)) {
          // "$.mileageKm" kommer när JSON inte går att läsa, t.ex. text i ett sifferfält.
          const field = key.replace('$.', '').toLowerCase()
          fieldErrors[field] = (value as string[]).join(' ')
        }
        message = 'Kontrollera fälten.'
      }
    } catch {
      // Svaret var inte JSON, vi använder standardtexten.
    }
    if (response.status === 401 && token) {
      // Token har gått ut. Logga ut och börja om.
      setToken(null)
      window.location.href = '/'
    }
    throw new ApiError(response.status, message, fieldErrors)
  }

  if (response.status === 204) {
    return undefined as T
  }
  return response.json() as Promise<T>
}

export function errorMessage(err: unknown): string {
  return err instanceof Error ? err.message : 'Något gick fel.'
}
