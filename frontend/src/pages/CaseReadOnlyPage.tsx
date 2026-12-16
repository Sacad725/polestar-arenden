import { useEffect, useState, type FormEvent } from 'react'
import { Link, useParams } from 'react-router'
import { api, ApiError, errorMessage } from '../api'
import { useUser } from '../auth'
import CaseFacts from '../components/CaseFacts'
import DecisionBox from '../components/DecisionBox'
import FieldError from '../components/FieldError'
import StatusBadge from '../components/StatusBadge'
import Timeline from '../components/Timeline'
import type { Case } from '../types'

// Teamledarens vy av ett ärende: uppgifter, beslut och hela tidslinjen (US-3.2).
// US-3.6 (Vy 9): ett beslut över 20 000 kr godkänns eller skickas tillbaka här.
function CaseReadOnlyPage() {
  const { id } = useParams()
  const user = useUser()
  const [claim, setClaim] = useState<Case | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const [comment, setComment] = useState('')
  const [saving, setSaving] = useState(false)
  const [formError, setFormError] = useState('')
  const [fieldErrors, setFieldErrors] = useState<Record<string, string>>({})
  const [done, setDone] = useState('')

  useEffect(() => {
    api<Case>(`/api/cases/${id}`)
      .then(setClaim)
      .catch((err) => setError(errorMessage(err)))
      .finally(() => setLoading(false))
  }, [id])

  // US-3.6 Godkänn (true) eller skicka tillbaka (false).
  async function answer(approve: boolean, e?: FormEvent) {
    e?.preventDefault()
    setSaving(true)
    setFormError('')
    setFieldErrors({})
    try {
      const result = await api<Case>(`/api/cases/${id}/teamlead-approval`, {
        method: 'POST',
        body: JSON.stringify({ approve, comment: approve ? null : comment }),
      })
      setClaim(result)
      setDone(approve
        ? 'Beslutet är godkänt. Verkstaden ser nu beslutet och motiveringen.'
        : 'Beslutet är skickat tillbaka till handläggaren.')
    } catch (err) {
      setFormError(errorMessage(err))
      if (err instanceof ApiError) {
        setFieldErrors(err.fieldErrors)
      }
    } finally {
      setSaving(false)
    }
  }

  if (loading) {
    return <p>Laddar ärendet…</p>
  }
  if (error || !claim) {
    return <p className="error" role="alert">{error || 'Ärendet finns inte'}</p>
  }

  const waiting = claim.status === 'WaitingForTeamLead'

  return (
    <section>
      <h2>Ärende {claim.caseNumber} <StatusBadge status={claim.status} role={user.role} /></h2>
      <CaseFacts c={claim} />
      {claim.decision && <DecisionBox decision={claim.decision} />}

      {done && <p className="success">{done}</p>}

      {waiting && claim.decision && (
        <form onSubmit={(e) => answer(false, e)} noValidate>
          <div className="warn">Beloppet är över 20 000 kr. Beslutet väntar på ditt godkännande.</div>
          <label htmlFor="comment">Kommentar till handläggaren (om du skickar tillbaka)</label>
          <textarea id="comment" rows={3} value={comment} onChange={(e) => setComment(e.target.value)} />
          <FieldError errors={fieldErrors} field="comment" />
          {formError && <p className="error" role="alert">{formError}</p>}
          <div className="row">
            <button type="submit" disabled={saving}>Skicka tillbaka</button>
            <button className="primary" type="button" disabled={saving} onClick={() => answer(true)}>
              {saving ? 'Sparar…' : 'Godkänn'}
            </button>
          </div>
        </form>
      )}

      <Timeline caseId={claim.id} version={claim.status} />
      <div className="row">
        <Link className="button" to="/alla-arenden">Tillbaka till alla ärenden</Link>
      </div>
    </section>
  )
}

export default CaseReadOnlyPage
