import { NavLink } from 'react-router'
import type { Role } from '../types'

// Menyn beror på rollen.
const links: Record<Role, { to: string; label: string }[]> = {
  Workshop: [{ to: '/arenden', label: 'Mina ärenden' }],
  Handler: [{ to: '/ko', label: 'Kö' }],
  TeamLead: [
    { to: '/statistik', label: 'Statistik' },
    { to: '/att-godkanna', label: 'Att godkänna' },
    { to: '/alla-arenden', label: 'Alla ärenden' },
  ],
}

function Nav({ role }: { role: Role }) {
  return (
    <nav>
      {links[role].map((l) => (
        <NavLink key={l.to} to={l.to} end={false}>{l.label}</NavLink>
      ))}
    </nav>
  )
}

export default Nav
