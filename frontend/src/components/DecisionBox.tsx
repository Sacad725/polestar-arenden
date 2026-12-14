import { formatDate, formatKr, outcomeNames, type Decision } from '../types'

// US-1.5 Beslut, belopp, motivering och datum.
function DecisionBox({ decision }: { decision: Decision }) {
  return (
    <div className="decision">
      <p>
        <b>Beslut:</b> {outcomeNames[decision.outcome]}
        {decision.approvedAmount != null && `, ${formatKr(decision.approvedAmount)}`}
      </p>
      <p><b>Motivering:</b> {decision.motivation}</p>
      <p className="note">Beslutat {formatDate(decision.decidedAt)} av {decision.decidedByName}</p>
    </div>
  )
}

export default DecisionBox
