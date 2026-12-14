import { createContext, useContext } from 'react'
import type { User } from './types'

// Den inloggade användaren, så att alla sidor kan läsa den.
export const UserContext = createContext<User | null>(null)

export function useUser(): User {
  const user = useContext(UserContext)
  if (!user) {
    throw new Error('Ingen inloggad användare')
  }
  return user
}
