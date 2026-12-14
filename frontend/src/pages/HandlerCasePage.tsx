import { useEffect, useState, type FormEvent } from 'react'
import { Link, useParams } from 'react-router'
import { api, ApiError, errorMessage } from '../api'
import { useUser } from '../auth'
import CaseFacts from '../components/CaseFacts'
import FieldError from '../components/FieldError'
import StatusBadge from '../components/StatusBadge'
import { formatKr, outcomeNames, type Case, type DecisionOutcome } from '../types'

// Vy 6 – Ärende och beslut (US-2.3)
function HandlerCasePage() {
  const { id } = useParams()
  const user = useUser()
  const [claim, setClaim] = useState<Case | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const [outcome, setOutcome] = useState<DecisionOutcome | ''>('')
  const [amount, setAmount] = useState('')
  const [motivation, setMotivation] = useState('')
  const [saving, setSaving] = useState(false)
  const [formError, setFormError] = useState('')
  const [fieldErrors, setFieldErrors] = useState<Record<string, string>>({})

  useEffect(() => {
    api<Case>(`/api/cases/${id}`)
      .then(setClaim)
      .catch((err) => setError(errorMessage(err)))
      .finally(() => setLoading(false))
  }, [id])

  async function decide(e: FormEvent) {
    e.preventDefault()
    setSaving(true)
    setFormError('')
    setFieldErrors({})
    try {
      const result = await api<Case>(`/api/cases/${id}/decision`, {
        method: 'POST',
        body: JSON.stringify({
          outcome: outcome || null,
          approvedAmount: outcome === 'PartiallyApproved' && amount !== '' ? Number(amount) : null,
          motivation,
        }),
      })
      setClaim(result)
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
    return (
      <section>
        <p className="error" role="alert">{error || 'Ärendet finns inte'}</p>
        <Link className="button" to="/ko">Tillbaka till kön</Link>
      </section>
    )
  }

  const isMine = claim.assignedToName === user.name
  const canDecide = isMine && claim.status === 'InProgress'

  return (
    <section>
      <h2>Ärende {claim.caseNumber} <StatusBadge status={claim.status} role={user.role} /></h2>
      <CaseFacts c={claim} />

      {claim.decision && (
        <div className="success">
          <b>Beslut sparat:</b> {outcomeNames[claim.decision.outcome]}
          {claim.decision.approvedAmount != null && `, ${formatKr(claim.decision.approvedAmount)}`}.
          Verkstaden ser nu beslutet och motiveringen.
          <br /><b>Motivering:</b> {claim.decision.motivation}
        </div>
      )}

      {canDecide && (
        <form onSubmit={decide} noValidate>
          <label htmlFor="outcome">Beslut *</label>
          <select id="outcome" value={outcome} onChange={(e) => setOutcome(e.target.value as DecisionOutcome | '')}>
            <option value="">Välj beslut</option>
            <option value="Approved">Godkänt</option>
            <option value="PartiallyApproved">Delvis godkänt</option>
            <option value="Rejected">Avslaget</option>
          </select>
          <FieldError errors={fieldErrors} field="outcome" />

          {outcome === 'PartiallyApproved' && (
            <>
              <label htmlFor="amount">Belopp (kr) *</label>
              <input id="amount" type="number" value={amount} onChange={(e) => setAmount(e.target.value)} />
              <FieldError errors={fieldErrors} field="approvedAmount" />
            </>
          )}

          <label htmlFor="motivation">Motivering *</label>
          <textarea id="motivation" rows={4} value={motivation} onChange={(e) => setMotivation(e.target.value)} />
          <FieldError errors={fieldErrors} field="motivation" />

          {formError && <p className="error" role="alert">{formError}</p>}

          <div className="row">
            <button className="primary" type="submit" disabled={saving}>
              {saving ? 'Sparar…' : 'Spara beslut'}
            </button>
          </div>
          <p className="note">Ett beslut kan inte ändras i efterhand.</p>
        </form>
      )}

      <div className="row">
        <Link className="button" to="/ko">Tillbaka till kön</Link>
      </div>
    </section>
  )
}

export default HandlerCasePage
