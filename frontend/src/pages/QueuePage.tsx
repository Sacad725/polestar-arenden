import { useCallback, useEffect, useState } from 'react'
import { useNavigate } from 'react-router'
import { api, errorMessage } from '../api'
import { useUser } from '../auth'
import StatusBadge from '../components/StatusBadge'
import { waitedSince, type CaseListItem } from '../types'

// Vy 5 – Kö (US-2.1) och Ta ärende (US-2.2)
function QueuePage() {
  const user = useUser()
  const navigate = useNavigate()
  const [queue, setQueue] = useState<CaseListItem[]>([])
  const [mine, setMine] = useState<CaseListItem[]>([])
  const [loading, setLoading] = useState(true)
  const [takingId, setTakingId] = useState<number | null>(null)
  const [error, setError] = useState('')

  const load = useCallback(async () => {
    try {
      const [q, m] = await Promise.all([
        api<CaseListItem[]>('/api/queue'),
        api<CaseListItem[]>('/api/cases?mine=true'),
      ])
      setQueue(q)
      setMine(m.filter((c) => c.status !== 'Decided'))
    } catch (err) {
      setError(errorMessage(err))
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    load()
  }, [load])

  async function take(c: CaseListItem) {
    setTakingId(c.id)
    setError('')
    try {
      await api(`/api/cases/${c.id}/assign`, { method: 'POST' })
      navigate(`/ko/arende/${c.id}`)
    } catch (err) {
      // T.ex. 409 "Ärendet är redan taget" om en kollega hann före.
      setError(errorMessage(err))
      setTakingId(null)
      await load()
    }
  }

  return (
    <section>
      <h2>Kö ({queue.length})</h2>
      <p className="note">Sortering: bilen står kvar först, sedan äldst först.</p>

      {loading && <p>Laddar kön…</p>}
      {error && <p className="error" role="alert">{error}</p>}
      {!loading && queue.length === 0 && <p>Kön är tom.</p>}

      {queue.length > 0 && (
        <table>
          <thead>
            <tr><th></th><th>Nr</th><th>Verkstad</th><th>Bil</th><th>Väntat</th><th></th></tr>
          </thead>
          <tbody>
            {queue.map((c) => (
              <tr key={c.id}>
                <td>{c.carStaysAtWorkshop && <span className="badge attention">Står kvar</span>}</td>
                <td>{c.caseNumber}</td>
                <td>{c.workshopName}</td>
                <td>{c.carModel}</td>
                <td>{waitedSince(c.submittedAt)}</td>
                <td>
                  <button className="primary" disabled={takingId !== null} onClick={() => take(c)}>
                    {takingId === c.id ? 'Tar…' : 'Ta ärende'}
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      <h3>Mina ärenden ({mine.length})</h3>
      {!loading && mine.length === 0 && <p className="note">Du har inga ärenden just nu.</p>}
      {mine.length > 0 && (
        <table>
          <thead>
            <tr><th>Nr</th><th>Verkstad</th><th>Bil</th><th>Status</th></tr>
          </thead>
          <tbody>
            {mine.map((c) => (
              <tr key={c.id} className="click" onClick={() => navigate(`/ko/arende/${c.id}`)}>
                <td>{c.caseNumber}</td>
                <td>{c.workshopName}</td>
                <td>{c.carModel}</td>
                <td><StatusBadge status={c.status} role={user.role} /></td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  )
}

export default QueuePage
