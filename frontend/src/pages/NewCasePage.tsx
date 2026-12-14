import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { api, ApiError, errorMessage } from '../api'
import FieldError from '../components/FieldError'
import { carModels, type Case } from '../types'

// Vy 3 – Nytt ärende (US-1.1)
function NewCasePage() {
  const [form, setForm] = useState({
    vin: '',
    carModel: '',
    firstRegistrationDate: '',
    mileageKm: '',
    faultDescription: '',
    estimatedCost: '',
    proposedType: '',
    carStaysAtWorkshop: false,
  })
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const [fieldErrors, setFieldErrors] = useState<Record<string, string>>({})
  const [created, setCreated] = useState<Case | null>(null)

  function update(field: keyof typeof form, value: string | boolean) {
    setForm({ ...form, [field]: value })
  }

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setSaving(true)
    setError('')
    setFieldErrors({})
    try {
      const result = await api<Case>('/api/cases', {
        method: 'POST',
        body: JSON.stringify({
          vin: form.vin || null,
          carModel: form.carModel || null,
          firstRegistrationDate: form.firstRegistrationDate || null,
          mileageKm: form.mileageKm === '' ? null : Number(form.mileageKm),
          faultDescription: form.faultDescription || null,
          estimatedCost: form.estimatedCost === '' ? null : Number(form.estimatedCost),
          proposedType: form.proposedType || null,
          carStaysAtWorkshop: form.carStaysAtWorkshop,
        }),
      })
      setCreated(result)
    } catch (err) {
      setError(errorMessage(err))
      if (err instanceof ApiError) {
        setFieldErrors(err.fieldErrors)
      }
    } finally {
      setSaving(false)
    }
  }

  if (created) {
    return (
      <section>
        <h2>Ärende {created.caseNumber} <span className="badge">Inskickat</span></h2>
        <p>
          Ärendet är skickat till Polestar.
          {created.carStaysAtWorkshop && ' Det ligger först i kön, eftersom bilen står kvar.'}
        </p>
        <div className="row">
          <Link className="button" to="/arenden">Tillbaka till mina ärenden</Link>
        </div>
      </section>
    )
  }

  return (
    <section>
      <h2>Nytt ärende</h2>
      <form onSubmit={handleSubmit} noValidate>
        <label htmlFor="vin">Chassinummer *</label>
        <input id="vin" value={form.vin} maxLength={17} onChange={(e) => update('vin', e.target.value)} />
        <FieldError errors={fieldErrors} field="vin" />

        <label htmlFor="carModel">Bilmodell *</label>
        <select id="carModel" value={form.carModel} onChange={(e) => update('carModel', e.target.value)}>
          <option value="">Välj modell</option>
          {carModels.map((m) => <option key={m}>{m}</option>)}
        </select>
        <FieldError errors={fieldErrors} field="carModel" />

        <label htmlFor="firstRegistrationDate">Första registrering *</label>
        <input id="firstRegistrationDate" type="date" value={form.firstRegistrationDate}
          onChange={(e) => update('firstRegistrationDate', e.target.value)} />
        <FieldError errors={fieldErrors} field="firstRegistrationDate" />

        <label htmlFor="mileageKm">Mätarställning (km) *</label>
        <input id="mileageKm" type="number" value={form.mileageKm} onChange={(e) => update('mileageKm', e.target.value)} />
        <FieldError errors={fieldErrors} field="mileageKm" />

        <label htmlFor="faultDescription">Felbeskrivning *</label>
        <textarea id="faultDescription" rows={4} value={form.faultDescription}
          onChange={(e) => update('faultDescription', e.target.value)} />
        <FieldError errors={fieldErrors} field="faultDescription" />

        <label htmlFor="estimatedCost">Uppskattad kostnad (kr) *</label>
        <input id="estimatedCost" type="number" value={form.estimatedCost} onChange={(e) => update('estimatedCost', e.target.value)} />
        <FieldError errors={fieldErrors} field="estimatedCost" />

        <label htmlFor="proposedType">Typ *</label>
        <select id="proposedType" value={form.proposedType} onChange={(e) => update('proposedType', e.target.value)}>
          <option value="">Välj typ</option>
          <option value="Warranty">Garanti</option>
          <option value="Goodwill">Goodwill</option>
        </select>
        <FieldError errors={fieldErrors} field="proposedType" />

        <label className="checkbox">
          <input type="checkbox" checked={form.carStaysAtWorkshop}
            onChange={(e) => update('carStaysAtWorkshop', e.target.checked)} />
          Bilen står kvar på verkstaden
        </label>

        {error && <p className="error" role="alert">{error}</p>}

        <div className="row">
          <Link className="button" to="/arenden">Avbryt</Link>
          <button className="primary" type="submit" disabled={saving}>
            {saving ? 'Skickar…' : 'Skicka in'}
          </button>
        </div>
      </form>
    </section>
  )
}

export default NewCasePage
