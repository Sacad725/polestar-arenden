import { formatDate, formatKr, outcomeNames, type Decision } from '../types'

// US-1.5 Beslut, belopp, motivering och datum. US-3.6: vem som godkände ett stort belopp.
function DecisionBox({ decision }: { decision: Decision }) {
  return (
    <div className="decision">
      <p>
        <b>Beslut:</b> {outcomeNames[decision.outcome]}
        {decision.approvedAmount != null && `, ${formatKr(decision.approvedAmount)}`}
      </p>
      <p><b>Motivering:</b> {decision.motivation}</p>
      <p className="note">Beslutat {formatDate(decision.decidedAt)} av {decision.decidedByName}</p>
      {decision.approvedByTeamLeadName && decision.approvedByTeamLeadAt && (
        <p className="note">
          Godkänt av teamledaren {decision.approvedByTeamLeadName} {formatDate(decision.approvedByTeamLeadAt)}
        </p>
      )}
    </div>
  )
}

export default DecisionBox
