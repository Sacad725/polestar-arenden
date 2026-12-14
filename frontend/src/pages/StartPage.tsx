import type { User } from '../types'

interface Props {
  user: User
}

// Startsidan för varje roll. Innehållet byggs i nästa stories.
function StartPage({ user }: Props) {
  if (user.role === 'Workshop') {
    return <h2>Mina ärenden – {user.workshopName}</h2>
  }
  if (user.role === 'Handler') {
    return <h2>Kö</h2>
  }
  return <h2>Statistik</h2>
}

export default StartPage
