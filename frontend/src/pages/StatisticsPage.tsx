import { useEffect, useState } from 'react'
import { api, errorMessage } from '../api'

interface DecisionTimeStats {
  decidedCount: number
  averageDays: number | null
  medianDays: number | null
  shareWithinGoal: number | null
  goalDays: number
  submittedCount: number
  shareSentBackForInfo: number | null
}

interface HandlerStats {
  handlerName: string
  decidedCount: number
  averageDays: number
  shareWithinGoal: number
}

function percent(share: number | null): string {
  return share == null ? '–' : `${Math.round(share * 100)} %`
}

function days(value: number | null): string {
  return value == null ? '–' : `${value.toLocaleString('sv-SE', { maximumFractionDigits: 1 })} dagar`
}

// Vy 7 – Statistik (US-3.1 och US-3.5)
function StatisticsPage() {
  const [stats, setStats] = useState<DecisionTimeStats | null>(null)
  const [perHandler, setPerHandler] = useState<HandlerStats[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    Promise.all([
      api<DecisionTimeStats>('/api/stats/decision-time'),
      api<HandlerStats[]>('/api/stats/per-handler'),
    ])
      .then(([s, h]) => {
        setStats(s)
        setPerHandler(h)
      })
      .catch((err) => setError(errorMessage(err)))
      .finally(() => setLoading(false))
  }, [])

  return (
    <section>
      <h2>Statistik</h2>
      {loading && <p>Laddar statistik…</p>}
      {error && <p className="error" role="alert">{error}</p>}
      {stats && (
        <>
          <div className="cards">
            <div className="card"><b>{percent(stats.shareWithinGoal)}</b>beslut inom {stats.goalDays} arbetsdagar</div>
            <div className="card"><b>{days(stats.averageDays)}</b>genomsnittlig beslutstid</div>
            <div className="card"><b>{days(stats.medianDays)}</b>median</div>
            <div className="card"><b>{percent(stats.shareSentBackForInfo)}</b>skickas tillbaka för komplettering</div>
          </div>
          <p className="note">
            Baserat på {stats.decidedCount} beslutade av {stats.submittedCount} inskickade ärenden.
            Beslutstiden räknas i vardagar. Tiden när ärendet väntar på verkstaden räknas inte.
          </p>

          <h3>Beslutstid per handläggare</h3>
          <table>
            <thead>
              <tr><th>Handläggare</th><th>Beslut</th><th>Genomsnitt</th><th>Inom 2 dagar</th></tr>
            </thead>
            <tbody>
              {perHandler.map((h) => (
                <tr key={h.handlerName}>
                  <td>{h.handlerName}</td>
                  <td>{h.decidedCount}</td>
                  <td>{days(h.averageDays)}</td>
                  <td>{percent(h.shareWithinGoal)}</td>
                </tr>
              ))}
            </tbody>
          </table>
          <p className="note">Bara teamledaren ser beslutstid per handläggare.</p>
        </>
      )}
    </section>
  )
}

export default StatisticsPage
