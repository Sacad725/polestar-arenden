import { useEffect, useState } from 'react'
import { api, errorMessage } from '../api'
import { waitedSince, type CaseListItem } from '../types'

// Vy 5 – Kö (US-2.1)
function QueuePage() {
  const [queue, setQueue] = useState<CaseListItem[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    api<CaseListItem[]>('/api/queue')
      .then(setQueue)
      .catch((err) => setError(errorMessage(err)))
      .finally(() => setLoading(false))
  }, [])

  return (
    <section>
      <h2>Kö ({queue.length})</h2>
      <p className="note">Sortering: bilen står kvar först, sedan äldst först.</p>

      {loading && <p>Laddar kön…</p>}
      {error && <p className="error" role="alert">{error}</p>}
      {!loading && !error && queue.length === 0 && <p>Kön är tom.</p>}

      {queue.length > 0 && (
        <table>
          <thead>
            <tr><th></th><th>Nr</th><th>Verkstad</th><th>Bil</th><th>Väntat</th></tr>
          </thead>
          <tbody>
            {queue.map((c) => (
              <tr key={c.id}>
                <td>{c.carStaysAtWorkshop && <span className="badge attention">Står kvar</span>}</td>
                <td>{c.caseNumber}</td>
                <td>{c.workshopName}</td>
                <td>{c.carModel}</td>
                <td>{waitedSince(c.submittedAt)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  )
}

export default QueuePage
