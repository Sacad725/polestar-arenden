import { Navigate } from 'react-router'
import { useUser } from '../auth'

// Startsidan beror på rollen (US-4.1).
function HomeRedirect() {
  const user = useUser()
  if (user.role === 'Workshop') {
    return <Navigate to="/arenden" replace />
  }
  if (user.role === 'Handler') {
    return <Navigate to="/ko" replace />
  }
  return <Navigate to="/statistik" replace />
}

export default HomeRedirect
