import BaseAPI from './baseAPI.js'

class SalarySystemAPI extends BaseAPI {
  constructor() {
    // Controller name provided by backend
    super('PaSalaryCompositionSystems')
  }
}

export default new SalarySystemAPI()
