import { useUser } from '../auth'

// Startsidor för handläggare och teamledare. Innehållet byggs i nästa stories.
function StartPage() {
  const user = useUser()
  return <h2>{user.role === 'Handler' ? 'Kö' : 'Statistik'}</h2>
}

export default StartPage
