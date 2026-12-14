import { useState, type FormEvent } from 'react'
import { api, setToken } from '../api'
import type { LoginResponse, User } from '../types'

interface Props {
  onLogin: (user: User) => void
}

// Vy 1 – Logga in (US-4.1)
function LoginPage({ onLogin }: Props) {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setLoading(true)
    setError('')
    try {
      const result = await api<LoginResponse>('/api/auth/login', {
        method: 'POST',
        body: JSON.stringify({ email, password }),
      })
      setToken(result.token)
      onLogin(result.user)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Något gick fel.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <section>
      <h2>Logga in</h2>
      <form onSubmit={handleSubmit}>
        <label htmlFor="email">E-post</label>
        <input id="email" type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />

        <label htmlFor="password">Lösenord</label>
        <input id="password" type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />

        {error && <p className="error" role="alert">{error}</p>}

        <div className="row">
          <button className="primary" type="submit" disabled={loading}>
            {loading ? 'Loggar in…' : 'Logga in'}
          </button>
        </div>
      </form>
      <p className="note">All data är påhittad. Testkonton finns i README.</p>
    </section>
  )
}

export default LoginPage
