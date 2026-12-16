export type Role = 'Workshop' | 'Handler' | 'TeamLead'
export type CaseStatus = 'Submitted' | 'InProgress' | 'WaitingForWorkshop' | 'WaitingForTeamLead' | 'Decided'
export type ClaimType = 'Warranty' | 'Goodwill'

export interface User {
  id: number
  email: string
  name: string
  role: Role
  workshopId: number | null
  workshopName: string | null
}

export interface LoginResponse {
  token: string
  user: User
}

export interface Case {
  id: number
  caseNumber: string
  workshopName: string
  createdByName: string
  assignedToName: string | null
  vin: string
  carModel: string
  firstRegistrationDate: string
  mileageKm: number
  faultDescription: string
  estimatedCost: number
  proposedType: ClaimType
  status: CaseStatus
  submittedAt: string
  carStaysAtWorkshop: boolean
  decision: Decision | null
  infoRequest: string | null
}

export const roleNames: Record<Role, string> = {
  Workshop: 'Verkstad',
  Handler: 'Handläggare',
  TeamLead: 'Teamledare',
}

export const statusNames: Record<CaseStatus, string> = {
  Submitted: 'Inskickat',
  InProgress: 'Under handläggning',
  WaitingForWorkshop: 'Väntar på verkstad',
  WaitingForTeamLead: 'Väntar på teamledare',
  Decided: 'Beslutat',
}

export const typeNames: Record<ClaimType, string> = {
  Warranty: 'Garanti',
  Goodwill: 'Goodwill',
}

export const carModels = ['Modell 2', 'Modell 3', 'Modell 4']

export function formatDate(iso: string): string {
  return new Date(iso).toLocaleString('sv-SE', { dateStyle: 'short', timeStyle: 'short' })
}

export function formatKr(amount: number): string {
  return `${amount.toLocaleString('sv-SE')} kr`
}

export interface CaseListItem {
  id: number
  caseNumber: string
  workshopName: string
  carModel: string
  proposedType: ClaimType
  status: CaseStatus
  carStaysAtWorkshop: boolean
  decision: Decision | null
  infoRequest: string | null
  assignedToName: string | null
  submittedAt: string
  decisionOutcome: DecisionOutcome | null
}

// "2 tim" eller "3 dagar" sedan ärendet skickades in.
export function waitedSince(iso: string): string {
  const hours = Math.floor((Date.now() - new Date(iso).getTime()) / 3_600_000)
  if (hours < 24) {
    return `${Math.max(hours, 0)} tim`
  }
  const days = Math.floor(hours / 24)
  return days === 1 ? '1 dag' : `${days} dagar`
}

export type DecisionOutcome = 'Approved' | 'PartiallyApproved' | 'Rejected'

export interface Decision {
  outcome: DecisionOutcome
  approvedAmount: number | null
  motivation: string
  decidedByName: string
  decidedAt: string
  // US-3.6: bara när teamledaren har godkänt ett belopp över 20 000 kr.
  approvedByTeamLeadName: string | null
  approvedByTeamLeadAt: string | null
}

export const outcomeNames: Record<DecisionOutcome, string> = {
  Approved: 'Godkänt',
  PartiallyApproved: 'Delvis godkänt',
  Rejected: 'Avslaget',
}

export interface CaseEvent {
  createdAt: string
  userName: string
  userRole: Role
  eventType: 'Created' | 'Assigned' | 'InfoRequested' | 'Complemented' | 'Decided' | 'TeamLeadApproved' | 'TeamLeadReturned'
  fromStatus: CaseStatus | null
  toStatus: CaseStatus
  comment: string | null
}

export const eventNames: Record<CaseEvent['eventType'], string> = {
  Created: 'Skapade ärendet',
  Assigned: 'Tog ärendet',
  InfoRequested: 'Begärde komplettering',
  Complemented: 'Kompletterade',
  Decided: 'Beslutade',
  TeamLeadApproved: 'Godkände beslutet',
  TeamLeadReturned: 'Skickade tillbaka beslutet',
}

// US-3.6: belopp över 20 000 kr kräver teamledarens godkännande (kundens svar i tråden).
export const TEAM_LEAD_LIMIT = 20_000
