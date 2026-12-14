import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router'
import { api, errorMessage } from '../api'
import { useUser } from '../auth'
import StatusBadge from '../components/StatusBadge'
import { formatDate, outcomeNames, typeNames, type CaseListItem } from '../types'

// Vy 2 – Mina ärenden (US-1.2)
function MyCasesPage() {
  const user = useUser()
  const navigate = useNavigate()
  const [cases, setCases] = useState<CaseListItem[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    api<CaseListItem[]>('/api/cases')
      .then(setCases)
      .catch((err) => setError(errorMessage(err)))
      .finally(() => setLoading(false))
  }, [])

  return (
    <section>
      <h2>Mina ärenden – {user.workshopName}</h2>
      <Link className="button primary" to="/arenden/nytt">+ Nytt ärende</Link>

      {loading && <p>Laddar ärenden…</p>}
      {error && <p className="error" role="alert">{error}</p>}
      {!loading && !error && cases.length === 0 && <p>Inga ärenden än.</p>}

      {cases.length > 0 && (
        <table>
          <thead>
            <tr><th>Nr</th><th>Bil</th><th>Typ</th><th>Status</th><th>Datum</th></tr>
          </thead>
          <tbody>
            {cases.map((c) => (
              <tr key={c.id} className="click" onClick={() => navigate(`/arenden/${c.id}`)}>
                <td>{c.caseNumber}</td>
                <td>{c.carModel}</td>
                <td>{typeNames[c.proposedType]}</td>
                <td>
                  <StatusBadge status={c.status} role={user.role} />
                  {c.decisionOutcome && ` ${outcomeNames[c.decisionOutcome]}`}
                </td>
                <td>{formatDate(c.submittedAt)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  )
}

export default MyCasesPage
