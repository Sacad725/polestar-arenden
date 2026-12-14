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

  constructor(status: number, message: string) {
    super(message)
    this.status = status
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
    try {
      const problem = await response.json()
      // Valideringsfel (400) har ett fält per fel, annars visar vi title.
      if (problem.errors) {
        message = Object.values(problem.errors).flat().join(' ')
      } else if (problem.title) {
        message = problem.title
      }
    } catch {
      // Svaret var inte JSON, vi använder standardtexten.
    }
    throw new ApiError(response.status, message)
  }

  if (response.status === 204) {
    return undefined as T
  }
  return response.json() as Promise<T>
}
