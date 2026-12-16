import { useEffect, useState } from 'react'
import { BrowserRouter, Navigate, Route, Routes } from 'react-router'
import './App.css'
import { api, getToken, setToken } from './api'
import { UserContext } from './auth'
import Nav from './components/Nav'
import AllCasesPage from './pages/AllCasesPage'
import ApprovalsPage from './pages/ApprovalsPage'
import CaseReadOnlyPage from './pages/CaseReadOnlyPage'
import HandlerCasePage from './pages/HandlerCasePage'
import HomeRedirect from './pages/HomeRedirect'
import LoginPage from './pages/LoginPage'
import MyCasesPage from './pages/MyCasesPage'
import NewCasePage from './pages/NewCasePage'
import QueuePage from './pages/QueuePage'
import StatisticsPage from './pages/StatisticsPage'
import WorkshopCasePage from './pages/WorkshopCasePage'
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
    <BrowserRouter>
      <header>
        <span>Ärenden garanti &amp; goodwill</span>
        {user && (
          <span>
            {user.name} ({roleNames[user.role]}){' '}
            <button onClick={logout}>Logga ut</button>
          </span>
        )}
      </header>
      {user && <Nav role={user.role} />}
      <main>
        {loading && <p>Laddar…</p>}
        {!loading && !user && <LoginPage onLogin={setUser} />}
        {!loading && user && (
          <UserContext.Provider value={user}>
            <Routes>
              <Route path="/" element={<HomeRedirect />} />
              {user.role === 'Workshop' && (
                <>
                  <Route path="/arenden" element={<MyCasesPage />} />
                  <Route path="/arenden/nytt" element={<NewCasePage />} />
                  <Route path="/arenden/:id" element={<WorkshopCasePage />} />
                </>
              )}
              {user.role === 'Handler' && (
                <>
                  <Route path="/ko" element={<QueuePage />} />
                  <Route path="/ko/arende/:id" element={<HandlerCasePage />} />
                </>
              )}
              {user.role === 'TeamLead' && (
                <>
                  <Route path="/statistik" element={<StatisticsPage />} />
                  <Route path="/att-godkanna" element={<ApprovalsPage />} />
                  <Route path="/alla-arenden" element={<AllCasesPage />} />
                  <Route path="/alla-arenden/:id" element={<CaseReadOnlyPage />} />
                </>
              )}
              <Route path="*" element={<Navigate to="/" replace />} />
            </Routes>
          </UserContext.Provider>
        )}
      </main>
    </BrowserRouter>
  )
}

export default App
