import axios from 'axios'

const apiClient = axios.create({
  baseURL: 'https://localhost:7104/api', // Thay đổi URL cho phù hợp
  headers: {
    'Content-Type': 'application/json',
  },
})

export const getItems = async () => {
  const response = await apiClient.get('/PaSalaryCompositions')
  return response.data
}
export const createItem = async (data) => {
  const response = await apiClient.post('/PaSalaryCompositions', data)
  return response.data
}

// Thêm các phương thức khác cho PUT, DELETE nếu cần
