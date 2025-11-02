import BaseAPI from './baseAPI.js'

class TreeAPI extends BaseAPI {
  constructor() {
    // Controller name provided by backend
    super('OrganizationTrees')
  }
}

export default new TreeAPI()
