//Hàm định dạng ngày tháng theo chuẩn Việt Nam
function formatDate(val) {
  if (!val) return ''
  const d = new Date(val)
  return isNaN(d.getTime()) ? '' : d.toLocaleDateString('vi-VN')
}

export { formatDate }
