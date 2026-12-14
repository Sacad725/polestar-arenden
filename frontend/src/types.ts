export type Role = 'Workshop' | 'Handler' | 'TeamLead'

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

export const roleNames: Record<Role, string> = {
  Workshop: 'Verkstad',
  Handler: 'Handläggare',
  TeamLead: 'Teamledare',
}
