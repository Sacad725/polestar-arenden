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

// Verkstadens ärende: Vy 4 Se beslut (US-1.5) och Vy 8 Komplettera (US-1.4)
function WorkshopCasePage() {
  const { id } = useParams()
  const user = useUser()
  const [claim, setClaim] = useState<Case | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const [form, setForm] = useState({ faultDescription: '', estimatedCost: '', mileageKm: '', reply: '' })
  const [saving, setSaving] = useState(false)
  const [formError, setFormError] = useState('')
  const [fieldErrors, setFieldErrors] = useState<Record<string, string>>({})
  const [sent, setSent] = useState(false)

  useEffect(() => {
    api<Case>(`/api/cases/${id}`)
      .then((c) => {
        setClaim(c)
        setForm({
          faultDescription: c.faultDescription,
          estimatedCost: String(c.estimatedCost),
          mileageKm: String(c.mileageKm),
          reply: '',
        })
      })
      .catch((err) => setError(errorMessage(err)))
      .finally(() => setLoading(false))
  }, [id])

  async function complement(e: FormEvent) {
    e.preventDefault()
    setSaving(true)
    setFormError('')
    setFieldErrors({})
    try {
      const result = await api<Case>(`/api/cases/${id}/complement`, {
        method: 'PUT',
        body: JSON.stringify({
          faultDescription: form.faultDescription,
          estimatedCost: form.estimatedCost === '' ? null : Number(form.estimatedCost),
          mileageKm: form.mileageKm === '' ? null : Number(form.mileageKm),
          reply: form.reply,
        }),
      })
      setClaim(result)
      setSent(true)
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
    // 404 om ärendet inte finns eller tillhör en annan verkstad.
    return (
      <section>
        <p className="error" role="alert">{error || 'Ärendet finns inte'}</p>
        <Link className="button" to="/arenden">Tillbaka till mina ärenden</Link>
      </section>
    )
  }

  return (
    <section>
      <h2>Ärende {claim.caseNumber} <StatusBadge status={claim.status} role={user.role} /></h2>
      <CaseFacts c={claim} />

      {claim.decision && <DecisionBox decision={claim.decision} />}

      {sent && <p className="success">Kompletteringen är skickad. Handläggaren fortsätter med ärendet.</p>}

      {claim.status === 'WaitingForWorkshop' && (
        <>
          <div className="warn">Handläggaren skriver: "{claim.infoRequest}"</div>
          <form onSubmit={complement} noValidate>
            <label htmlFor="faultDescription">Felbeskrivning *</label>
            <textarea id="faultDescription" rows={4} value={form.faultDescription}
              onChange={(e) => setForm({ ...form, faultDescription: e.target.value })} />
            <FieldError errors={fieldErrors} field="faultDescription" />

            <label htmlFor="estimatedCost">Uppskattad kostnad (kr) *</label>
            <input id="estimatedCost" type="number" value={form.estimatedCost}
              onChange={(e) => setForm({ ...form, estimatedCost: e.target.value })} />
            <FieldError errors={fieldErrors} field="estimatedCost" />

            <label htmlFor="mileageKm">Mätarställning (km) *</label>
            <input id="mileageKm" type="number" value={form.mileageKm}
              onChange={(e) => setForm({ ...form, mileageKm: e.target.value })} />
            <FieldError errors={fieldErrors} field="mileageKm" />

            <label htmlFor="reply">Ditt svar *</label>
            <textarea id="reply" rows={3} value={form.reply} onChange={(e) => setForm({ ...form, reply: e.target.value })} />
            <FieldError errors={fieldErrors} field="reply" />

            {formError && <p className="error" role="alert">{formError}</p>}

            <div className="row">
              <button className="primary" type="submit" disabled={saving}>
                {saving ? 'Skickar…' : 'Skicka komplettering'}
              </button>
            </div>
          </form>
        </>
      )}

      <Timeline caseId={claim.id} version={claim.status} />

      <div className="row">
        <Link className="button" to="/arenden">Tillbaka till mina ärenden</Link>
      </div>
    </section>
  )
}

export default WorkshopCasePage
