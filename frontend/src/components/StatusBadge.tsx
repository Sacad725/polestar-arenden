import type { CaseStatus, Role } from '../types'
import { statusNames } from '../types'

interface Props {
  status: CaseStatus
  role: Role
}

// Verkstaden ser "Behöver komplettering" när ärendet väntar på dem (US-1.2).
function StatusBadge({ status, role }: Props) {
  if (status === 'WaitingForWorkshop' && role === 'Workshop') {
    return <span className="badge attention">Behöver komplettering</span>
  }
  return <span className="badge">{statusNames[status]}</span>
}

export default StatusBadge
