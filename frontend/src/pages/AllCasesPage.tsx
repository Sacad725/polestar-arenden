import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router'
import { api, errorMessage } from '../api'
import { useUser } from '../auth'
import StatusBadge from '../components/StatusBadge'
import { formatDate, outcomeNames, type CaseListItem } from '../types'

// Teamledaren ser alla ärenden från alla verkstäder.
function AllCasesPage() {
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
      <h2>Alla ärenden ({cases.length})</h2>
      {loading && <p>Laddar ärenden…</p>}
      {error && <p className="error" role="alert">{error}</p>}
      {cases.length > 0 && (
        <table>
          <thead>
            <tr><th>Nr</th><th>Verkstad</th><th>Bil</th><th>Status</th><th>Ansvarig</th><th>Datum</th></tr>
          </thead>
          <tbody>
            {cases.map((c) => (
              <tr key={c.id} className="click" onClick={() => navigate(`/alla-arenden/${c.id}`)}>
                <td>{c.caseNumber}</td>
                <td>{c.workshopName}</td>
                <td>{c.carModel}</td>
                <td>
                  <StatusBadge status={c.status} role={user.role} />
                  {c.decisionOutcome && ` ${outcomeNames[c.decisionOutcome]}`}
                </td>
                <td>{c.assignedToName ?? '–'}</td>
                <td>{formatDate(c.submittedAt)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  )
}

export default AllCasesPage
