import SalaryCompositionAPI from '../apis/apiSalary.js'

// Convert text inputs to expected backend shape/types
export function normalizeSalaryCompositionForm(form = {}) {
  const toByteOrNull = (v) => {
    if (v === undefined || v === null || v === '') return null
    const n = Number(v)
    return Number.isNaN(n) ? null : n
  }

  // Convert UI-coded values back to API-coded values when applicable
  const mapNatureToApi = (uiVal) => {
    const n = toByteOrNull(uiVal)
    if (n === null) return null
    // UI uses 1..3, API expects 0..2
    const api = n - 1
    return api >= 0 && api <= 2 ? api : n
  }
  const mapValueTypeToApi = (uiVal) => {
    const n = toByteOrNull(uiVal)
    if (n === null) return null
    // UI uses 1..5, API expects 0..4
    const api = n - 1
    return api >= 0 && api <= 4 ? api : n
  }

  // Radios: MsForm uses '1'|'2'|'3' for tax type; API expects 0..2
  const mapTaxToApi = (v) => {
    if (v === undefined || v === null || v === '') return null
    const n = Number(v)
    if (Number.isNaN(n)) return null
    const api = n - 1
    return api >= 0 && api <= 2 ? api : null
  }
  // Payslip display: 'yes'|'no'|'nonzero' -> 1|0|2
  const mapPayslipToApi = (v) => {
    if (v === 'yes') return 1
    if (v === 'no') return 0
    if (v === 'nonzero') return 2
    return null
  }

  // Build top-level payload expected by API (no wrapper object)
  const payload = {
    salaryCompositionCode: (form.SalaryCompositionCode || '').trim(),
    salaryCompositionName: (form.SalaryCompositionName || '').trim(),
    salaryCompositionNature: mapNatureToApi(form.SalaryCompositionNature),
    salaryCompositionType: toByteOrNull(form.SalaryCompositionType),
    salaryCompositionValueType: mapValueTypeToApi(
      form.SalaryCompositionValueType ?? form.salaryCompositionValueType,
    ),
    salaryCompositionDescription: (
      form.SalaryCompositionDescription ??
      form.salaryCompositionDescription ??
      ''
    ).trim(),
    salaryCompositionIsActive: form.salaryCompositionIsActive === false ? false : true,
    // Optional/derived fields when available
    natureTaxType: mapTaxToApi(form.natureTaxType),
    salaryCompositionIsStandard: !!form.salaryCompositionIsStandard,
    salaryCompositionStandard: form.salaryCompositionStandard ?? null,
    valueFormula: form.valueFormula ?? null,
    structureType: toByteOrNull(form.structureType),
    structureLevel: toByteOrNull(form.structureLevel),
    valueSourceId: form.valueSourceId ?? null,
    salaryCompositionDisplayPayslip: mapPayslipToApi(form.salaryCompositionDisplayPayslip),
    salaryCompositionSource: 1, // 1: Tự thêm (per listing)
  }

  return payload
}

export function createSalaryComposition(form) {
  const payload = normalizeSalaryCompositionForm(form)
  // Optional debug payload to help diagnose 400 responses
  console.debug('POST PaSalaryCompositions payload:', payload)
  return SalaryCompositionAPI.post(payload)
}

export function getAllSalaryCompositions() {
  return SalaryCompositionAPI.getAll()
}
export async function getSalaryCompositionById(id) {
  try {
    const res = await SalaryCompositionAPI.getById(id)
    return res
  } catch (error) {
    console.error('Error fetching salary composition by id:', id, error)
    throw error
  }
}

export function deleteSalaryCompositionById(id) {
  return SalaryCompositionAPI.delete(id)
}

export function updateSalaryComposition(id, form) {
  const payload = normalizeSalaryCompositionForm(form)
  console.debug('PUT PaSalaryCompositions payload:', id, payload)
  return SalaryCompositionAPI.put(id, payload)
}

// Update only the active status flag for a salary composition by id
// Whitelist fields we send back on full PUT to avoid server rejecting unknown props
function buildPutPayloadFromApiData(data = {}) {
  return {
    salaryCompositionCode: data.salaryCompositionCode ?? null,
    salaryCompositionName: data.salaryCompositionName ?? null,
    salaryCompositionNature: data.salaryCompositionNature ?? null,
    salaryCompositionType: data.salaryCompositionType ?? null,
    salaryCompositionValueType: data.salaryCompositionValueType ?? null,
    salaryCompositionDescription: data.salaryCompositionDescription ?? null,
    salaryCompositionIsActive: data.salaryCompositionIsActive ?? true,
    natureTaxType: data.natureTaxType ?? null,
    salaryCompositionIsStandard: data.salaryCompositionIsStandard ?? false,
    salaryCompositionStandard: data.salaryCompositionStandard ?? null,
    valueFormula: data.valueFormula ?? null,
    structureType: data.structureType ?? null,
    structureLevel: data.structureLevel ?? null,
    valueSourceId: data.valueSourceId ?? null,
    salaryCompositionDisplayPayslip: data.salaryCompositionDisplayPayslip ?? null,
    salaryCompositionSource: data.salaryCompositionSource ?? 1,
  }
}

export async function updateSalaryCompositionActive(id, isActive) {
  // Fetch current record to construct a full payload, only toggling the active flag
  const res = await SalaryCompositionAPI.getById(id)
  const current = res?.data || {}
  const payload = buildPutPayloadFromApiData({ ...current, salaryCompositionIsActive: !!isActive })
  console.debug('PUT PaSalaryCompositions active(full) payload:', id, payload)
  return SalaryCompositionAPI.put(id, payload)
}

// Fetch value sources for Select (id, code, name)
export async function getValueSources() {
  const res = await SalaryCompositionAPI.getValueSources()
  const list = Array.isArray(res?.data) ? res.data : []
  // Normalize to consistent option shape for Select
  return list.map((x) => ({
    id: x.salaryCompositionId ?? x.id ?? x.SalaryCompositionId,
    code: x.salaryCompositionCode ?? x.code ?? x.SalaryCompositionCode,
    name: x.salaryCompositionName ?? x.name ?? x.SalaryCompositionName,
  }))
}

// Create a new salary composition by copying from System catalog by id
export function createSalaryCompositionFromSystem(systemId) {
  // Use absolute route matching the backend endpoint name
  return SalaryCompositionAPI.createFromSystemByRoute(systemId)
}
