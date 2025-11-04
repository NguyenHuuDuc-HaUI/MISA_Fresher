import BaseAPI, { API_BASE_URL } from './baseAPI.js'

class SalaryCompositionAPI extends BaseAPI {
  constructor() {
    super('PaSalaryCompositions') // tên controller trên API
  }

  // Nếu sau này có hàm riêng, ví dụ:
  // getByType(type) {
  //   return axios.get(`${BASE_URL}${this.controller}/type/${type}`);
  // }

  getValueSources() {
    return this.getPath('value-sources')
  }

  // Create a salary composition by copying from the system by id
  createFromSystem(id) {
    return this.postPath(`from-system/${id}`)
  }

  // Some endpoints may live under a different route name than this.controller
  // e.g., POST https://localhost:7104/api/salary-composition/from-system/{id}
  createFromSystemByRoute(id) {
    return fetch(`${API_BASE_URL}salary-composition/from-system/${id}`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: null,
    }).then(async (res) => {
      if (!res.ok) {
        const text = await res.text().catch(() => '')
        const err = new Error(text || `HTTP ${res.status}`)
        err.status = res.status
        throw err
      }
      // In case server returns 201 with JSON body
      const contentType = res.headers.get('content-type') || ''
      if (contentType.includes('application/json')) return res.json()
      return null
    })
  }
}

export default new SalaryCompositionAPI()
