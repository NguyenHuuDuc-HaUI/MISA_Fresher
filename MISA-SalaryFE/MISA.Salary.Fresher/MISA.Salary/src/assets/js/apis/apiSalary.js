import BaseAPI from './baseAPI.js'

class SalaryCompositionAPI extends BaseAPI {
  constructor() {
    super('PaSalaryCompositions') // tên controller trên API
  }

  // Nếu sau này có hàm riêng, ví dụ:
  // getByType(type) {
  //   return axios.get(`${BASE_URL}${this.controller}/type/${type}`);
  // }
}

export default new SalaryCompositionAPI()
