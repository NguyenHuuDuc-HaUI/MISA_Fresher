import axios from 'axios'

const BASE_URL = 'https://localhost:7104/api/'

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
}
