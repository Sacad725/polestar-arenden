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
  assignedToName: string | null
  submittedAt: string
}
