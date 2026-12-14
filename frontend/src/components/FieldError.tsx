interface Props {
  errors: Record<string, string>
  field: string
}

// Visar felet under ett fält i ett formulär.
function FieldError({ errors, field }: Props) {
  const message = errors[field.toLowerCase()]
  if (!message) {
    return null
  }
  return <span className="field-error">{message}</span>
}

export default FieldError
