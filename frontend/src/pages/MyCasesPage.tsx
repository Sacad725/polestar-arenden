import { Link } from 'react-router'
import { useUser } from '../auth'

// Vy 2 – Mina ärenden (verkstad). Listan byggs i US-1.2.
function MyCasesPage() {
  const user = useUser()
  return (
    <section>
      <h2>Mina ärenden – {user.workshopName}</h2>
      <Link className="button primary" to="/arenden/nytt">+ Nytt ärende</Link>
    </section>
  )
}

export default MyCasesPage
