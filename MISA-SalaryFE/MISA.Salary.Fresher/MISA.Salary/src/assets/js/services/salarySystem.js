import SalarySystemAPI from '../apis/apiSystem.js'

export function getAllSalarySystems() {
  return SalarySystemAPI.getAll()
}
