import { useEffect, useState } from 'react'
import './App.css'
import { api, getToken, setToken } from './api'
import LoginPage from './pages/LoginPage'
import StartPage from './pages/StartPage'
import { roleNames, type User } from './types'

function App() {
  const [user, setUser] = useState<User | null>(null)
  const [loading, setLoading] = useState(getToken() !== null)

  // Om det finns en sparad token: fråga API:t vem vi är.
  useEffect(() => {
    if (!getToken()) {
      return
    }
    api<User>('/api/auth/me')
      .then(setUser)
      .catch(() => setToken(null))
      .finally(() => setLoading(false))
  }, [])

  function logout() {
    setToken(null)
    setUser(null)
  }

  return (
    <>
      <header>
        <span>Ärenden garanti &amp; goodwill</span>
        {user && (
          <span>
            {user.name} ({roleNames[user.role]}){' '}
            <button onClick={logout}>Logga ut</button>
          </span>
        )}
      </header>
      <main>
        {loading && <p>Laddar…</p>}
        {!loading && !user && <LoginPage onLogin={setUser} />}
        {!loading && user && <StartPage user={user} />}
      </main>
    </>
  )
}

export default App
