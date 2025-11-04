import axios from 'axios'

const BASE_URL = 'https://localhost:7104/api/'
// Export base URL for absolute-path endpoints that are not under a single controller
export const API_BASE_URL = BASE_URL

export default class BaseAPI {
  constructor(controllerName) {
    this.controller = controllerName
  }

  getAll() {
    return axios.get(`${BASE_URL}${this.controller}`)
  }

  getById(id) {
    return axios.get(`${BASE_URL}${this.controller}/${id}`)
  }

  post(data) {
    return axios.post(`${BASE_URL}${this.controller}`, data)
  }

  put(id, data) {
    return axios.put(`${BASE_URL}${this.controller}/${id}`, data)
  }

  delete(id) {
    return axios.delete(`${BASE_URL}${this.controller}/${id}`)
  }

  // GET to a sub-path under the controller, e.g., this.getPath('value-sources')
  getPath(path) {
    const p = String(path || '').replace(/^\/+|\/+$/g, '')
    return axios.get(`${BASE_URL}${this.controller}/${p}`)
  }

  // POST to a sub-path under the controller
  postPath(path, data = {}) {
    const p = String(path || '').replace(/^\/+|\/+$/g, '')
    return axios.post(`${BASE_URL}${this.controller}/${p}`, data)
  }
}
