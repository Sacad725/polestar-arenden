import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router'
import { api, errorMessage } from '../api'
import { formatDate, type CaseListItem } from '../types'

// Vy 9 – Att godkänna (US-3.6, UC-6): beslut över 20 000 kr som väntar på teamledaren.
function ApprovalsPage() {
  const navigate = useNavigate()
  const [cases, setCases] = useState<CaseListItem[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    api<CaseListItem[]>('/api/cases')
      .then((all) => setCases(all.filter((c) => c.status === 'WaitingForTeamLead')))
      .catch((err) => setError(errorMessage(err)))
      .finally(() => setLoading(false))
  }, [])

  return (
    <section>
      <h2>Att godkänna ({cases.length})</h2>
      <p className="note">Beslut med belopp över 20 000 kr väntar här på ditt godkännande.</p>
      {loading && <p>Laddar ärenden…</p>}
      {error && <p className="error" role="alert">{error}</p>}
      {!loading && !error && cases.length === 0 && <p>Inga beslut väntar på godkännande.</p>}
      {cases.length > 0 && (
        <table>
          <thead>
            <tr><th>Nr</th><th>Verkstad</th><th>Bil</th><th>Handläggare</th><th>Datum</th></tr>
          </thead>
          <tbody>
            {cases.map((c) => (
              <tr key={c.id} className="click" onClick={() => navigate(`/alla-arenden/${c.id}`)}>
                <td>{c.caseNumber}</td>
                <td>{c.workshopName}</td>
                <td>{c.carModel}</td>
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

export default ApprovalsPage
