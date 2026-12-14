import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router'
import { api, errorMessage } from '../api'
import { useUser } from '../auth'
import CaseFacts from '../components/CaseFacts'
import DecisionBox from '../components/DecisionBox'
import StatusBadge from '../components/StatusBadge'
import Timeline from '../components/Timeline'
import type { Case } from '../types'

// Teamledarens vy av ett ärende: uppgifter, beslut och hela tidslinjen (US-3.2).
function CaseReadOnlyPage() {
  const { id } = useParams()
  const user = useUser()
  const [claim, setClaim] = useState<Case | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    api<Case>(`/api/cases/${id}`)
      .then(setClaim)
      .catch((err) => setError(errorMessage(err)))
      .finally(() => setLoading(false))
  }, [id])

  if (loading) {
    return <p>Laddar ärendet…</p>
  }
  if (error || !claim) {
    return <p className="error" role="alert">{error || 'Ärendet finns inte'}</p>
  }

  return (
    <section>
      <h2>Ärende {claim.caseNumber} <StatusBadge status={claim.status} role={user.role} /></h2>
      <CaseFacts c={claim} />
      {claim.decision && <DecisionBox decision={claim.decision} />}
      <Timeline caseId={claim.id} version={claim.status} />
      <div className="row">
        <Link className="button" to="/alla-arenden">Tillbaka till alla ärenden</Link>
      </div>
    </section>
  )
}

export default CaseReadOnlyPage
