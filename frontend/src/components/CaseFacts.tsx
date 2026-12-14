import { formatDate, formatKr, typeNames, type Case } from '../types'

// Uppgifterna som verkstaden skickade in.
function CaseFacts({ c }: { c: Case }) {
  return (
    <>
      <p>
        {c.carModel} · chassinummer {c.vin} · första registrering {c.firstRegistrationDate} ·{' '}
        {c.mileageKm.toLocaleString('sv-SE')} km · Kostnad {formatKr(c.estimatedCost)} · Föreslagen typ: {typeNames[c.proposedType]}
      </p>
      <p>Fel: {c.faultDescription}</p>
      <p className="note">
        {c.workshopName} · skickat {formatDate(c.submittedAt)} av {c.createdByName}
        {c.carStaysAtWorkshop && ' · bilen står kvar'}
        {c.assignedToName && ` · ansvarig: ${c.assignedToName}`}
      </p>
    </>
  )
}

export default CaseFacts
