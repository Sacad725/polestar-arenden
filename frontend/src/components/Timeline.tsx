import { useEffect, useState } from 'react'
import { api, errorMessage } from '../api'
import { eventNames, formatDate, roleNames, statusNames, type CaseEvent } from '../types'

interface Props {
  caseId: number
  // Ändras när ärendet ändras, så att historiken laddas om.
  version: string
}

// US-3.2 Historik: vem gjorde vad och när.
function Timeline({ caseId, version }: Props) {
  const [events, setEvents] = useState<CaseEvent[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    api<CaseEvent[]>(`/api/cases/${caseId}/events`)
      .then(setEvents)
      .catch((err) => setError(errorMessage(err)))
      .finally(() => setLoading(false))
  }, [caseId, version])

  return (
    <>
      <h3>Historik</h3>
      {loading && <p>Laddar historik…</p>}
      {error && <p className="error" role="alert">{error}</p>}
      {!loading && !error && (
        <table>
          <tbody>
            {events.map((e, i) => (
              <tr key={i}>
                <td>{formatDate(e.createdAt)}</td>
                <td>{e.userName} ({roleNames[e.userRole]})</td>
                <td>
                  {eventNames[e.eventType]}
                  {e.comment && <span className="note">: "{e.comment}"</span>}
                </td>
                <td><span className="badge">{statusNames[e.toStatus]}</span></td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  )
}

export default Timeline
