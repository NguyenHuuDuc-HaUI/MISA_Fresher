<template>
  <div class="form-wrap">
    <!-- Tên thành phần -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Tên thành phần <span class="required">*</span></label>
      <div class="input-text1">
        <InputText
          ref="firstInputRef"
          v-model="form.SalaryCompositionName"
          @input="onInput('name')"
          class="input-text align-items-center"
        />
        <div v-if="errors.name" class="error-text">{{ errors.name }}</div>
      </div>
    </div>

    <!-- Mã thành phần -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Mã thành phần <span class="required">*</span></label>
      <div class="input-text1">
        <InputText
          v-model="form.SalaryCompositionCode"
          @input="onInput('code')"
          placeholder="Nhập mã viết liền"
          class="input-text align-items-center"
        />
        <div v-if="errors.code" class="error-text">{{ errors.code }}</div>
      </div>
    </div>

    <!-- Đơn vị áp dụng -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Đơn vị áp dụng</label>
      <template v-if="!readonly">
        <!-- Thay Select bằng MsTree (giống cách dùng trong ActionSalary) -->
        <MsTree class="input-text ms-tree-form" />
      </template>
      <span v-else class="readonly-text input-text">{{ display.unitName || '—' }}</span>
    </div>

    <!-- Loại thành phần -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Loại thành phần <span class="required">*</span></label>
      <div class="input-text1">
        <template v-if="!readonly">
          <Select
            v-model="form.SalaryCompositionType"
            :options="typeOptions"
            optionLabel="name"
            optionValue="value"
            class="input-select align-items-center"
            @change="onSelect('type')"
          />
        </template>
        <span v-else class="readonly-text">{{
          display.typeName || resolveTypeName(form.SalaryCompositionType) || '—'
        }}</span>
        <div v-if="errors.type && !readonly" class="error-text">{{ errors.type }}</div>
      </div>
    </div>

    <!-- Tính chất + Radio -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Tính chất <span class="required">*</span></label>
      <div class="nature-group d-flex align-items-center input-text">
        <div class="input-text1">
          <Select
            v-model="form.SalaryCompositionNature"
            :options="natureOptions"
            optionLabel="name"
            optionValue="value"
            class="input-select align-items-center"
            @change="onSelect('nature')"
          />
          <div v-if="errors.nature" class="error-text">{{ errors.nature }}</div>
        </div>
        <!-- Thu nhập: hiển thị 3 radio -->
        <div
          v-if="form.SalaryCompositionNature === 1"
          class="nature-radios d-flex align-items-center"
        >
          <MsRadioButton
            inputId="tax1"
            name="tax"
            value="1"
            v-model="form.natureTaxType"
            label="Chịu thuế"
          />
          <MsRadioButton
            inputId="tax2"
            name="tax"
            value="2"
            v-model="form.natureTaxType"
            label="Miễn thuế toàn phần"
          />
          <MsRadioButton
            inputId="tax3"
            name="tax"
            value="3"
            v-model="form.natureTaxType"
            label="Miễn thuế một phần"
          />
        </div>
        <!-- Khấu trừ: hiển thị 1 checkbox -->
        <div
          v-else-if="form.SalaryCompositionNature === 2"
          class="nature-deduct d-flex align-items-center"
        >
          <MsCheckbox v-model="form.natureIsTaxDeducted" id="deductTax" />
          <label class="lblNature" for="deductTax">Giảm trừ khi tính thuế</label>
        </div>
        <!-- Khác: không hiển thị gì thêm -->
      </div>
    </div>

    <!-- Định mức -->
    <div v-if="form.SalaryCompositionNature !== 3" class="form-row d-flex align-items-start">
      <label class="form-label">Định mức</label>
      <Textarea
        v-model="form.salaryCompositionStandard"
        autoResize
        rows="3"
        placeholder="Tự động gợi ý công thức và tham số khi gõ"
        class="input-text align-items-center"
      />
    </div>

    <!-- Checkbox vượt định mức -->
    <div v-if="form.SalaryCompositionNature !== 3" class="form-row d-flex align-items-center">
      <label class="form-label"></label>
      <div class="d-flex align-items-center gap-8">
        <MsCheckbox v-model="form.salaryCompositionIsStandard" id="allowExceed" />
        <label for="allowExceed">Cho phép giá trị tính vượt quá định mức</label>
      </div>
    </div>

    <!-- Kiểu giá trị -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Kiểu giá trị</label>
      <Select
        v-model="form.SalaryCompositionValueType"
        :options="valueTypes"
        optionLabel="name"
        optionValue="id"
        class="input-select align-items-center"
      />
    </div>

    <!-- Giá trị -->
    <div class="form-row d-flex align-items-start">
      <label class="form-label">Giá trị</label>
      <div class="value-block input-text1" v-if="!readonly">
        <div class="d-flex align-items-center value-line">
          <MsRadioButton
            inputId="vm1"
            name="valueMode"
            value="autoSum"
            v-model="form.salaryCompositionValue"
            label="Tự động cộng tổng giá trị của các nhân viên"
          />
          <Select
            v-model="form.structureType"
            :options="valueScopes"
            optionLabel="name"
            class="input-select align-items-center ml-12"
            :disabled="form.salaryCompositionValue === 'formula'"
          />
          <span class="info-icon" title="Chọn phạm vi áp dụng">i</span>
        </div>
        <Select
          v-if="form.salaryCompositionValue === 'autoSum'"
          v-model="form.valueSourceId"
          :options="valueSources"
          optionLabel="name"
          optionValue="id"
          class="input-select align-items-center ml-12"
          style="margin-bottom: 16px; width: 600px"
        >
          <template #option="{ option }">
            <span style="font-weight: bold;">{{ option.name }} </span>
            <span v-if="option.code" class="muted"> ({{ option.code }})</span>
          </template>
          <template #value="{ value, placeholder }">
            <span v-if="value !== undefined && value !== null && value !== ''">
              {{ valueSourceNameById(value) || placeholder }}
            </span>
            <span v-else>{{ placeholder }}</span>
          </template>
        </Select>

        <div class="d-flex align-items-center value-line">
          <MsRadioButton
            inputId="vm2"
            name="valueMode"
            value="formula"
            v-model="form.salaryCompositionValue"
            label="Tính theo công thức tự đặt"
          />
        </div>

        <Textarea
          v-if="form.salaryCompositionValue === 'formula'"
          v-model="form.valueFormula"
          autoResize
          rows="3"
          placeholder="Tự động gợi ý công thức và tham số khi gõ"
          class="input-text mt-8"
        />
      </div>
      <div class="value-readonly input-text1" v-else>
        <div><strong>Chế độ:</strong> {{ display.valueModeLabel }}</div>
        <div v-if="display.structureTypeName">
          <strong>Phạm vi:</strong> {{ display.structureTypeName }}
        </div>
        <div v-if="display.valueSourceName">
          <strong>Nguồn:</strong> {{ display.valueSourceName }}
        </div>
        <div v-if="form.valueFormula" class="mt-8">
          <strong>Công thức:</strong>
          <pre class="code-block">{{ form.valueFormula }}</pre>
        </div>
      </div>
    </div>

    <!-- Mô tả -->
    <div class="form-row d-flex align-items-start">
      <label class="form-label">Mô tả</label>
      <Textarea
        v-model="form.SalaryCompositionDescription"
        autoResize
        rows="3"
        class="input-text"
      />
    </div>

    <!-- Hiển thị trên phiếu lương -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Hiển thị trên phiếu lương</label>
      <div class="d-flex align-items-center payslip-group">
        <MsRadioButton
          inputId="ps1"
          name="payslip"
          value="yes"
          v-model="form.salaryCompositionDisplayPayslip"
          label="Có"
        />
        <MsRadioButton
          inputId="ps2"
          name="payslip"
          value="no"
          v-model="form.salaryCompositionDisplayPayslip"
          label="Không"
        />
        <MsRadioButton
          inputId="ps3"
          name="payslip"
          value="nonzero"
          v-model="form.salaryCompositionDisplayPayslip"
          label="Chỉ hiển thị nếu giá trị khác 0"
        />
      </div>
    </div>

    <!-- Nguồn tạo -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Nguồn tạo</label>
      <span class="muted">{{ sourceLabel(form.salaryCompositionSource) || '—' }}</span>
    </div>

    <!-- Trạng thái (chỉ hiển thị trong ViewSalary) -->
    <div v-if="showStatus" class="form-row d-flex align-items-center">
      <label class="form-label">Trạng thái</label>
      <div class="d-flex align-items-center payslip-group">
        <MsRadioButton
          inputId="st1"
          name="active"
          :value="true"
          v-model="form.salaryCompositionIsActive"
          label="Đang theo dõi"
        />
        <MsRadioButton
          inputId="st2"
          name="active"
          :value="false"
          v-model="form.salaryCompositionIsActive"
          label="Ngừng theo dõi"
        />
      </div>
    </div>

    <!-- Toast container -->
    <MsToast ref="toastRef" />
  </div>
</template>
<script setup>
import MsButton from '@/components/bases/ms-button/MsButton.vue'
import { ref, reactive, onMounted, nextTick } from 'vue'
import InputText from 'primevue/inputtext'
import Textarea from 'primevue/textarea'
import MsCheckbox from '@/components/bases/ms-checkbox/MsCheckbox.vue'
import MsRadioButton from '@/components/bases/ms-radiobutton/MsRadioButton.vue'
import { createSalaryComposition, getValueSources } from '@/assets/js/services/salaryCompositionService.js'
import MsToast from '@/components/bases/ms-toast/MsToast.vue'
import MsTree from '@/components/bases/ms-tree/MsTree.vue'

const props = defineProps({
  autoFocus: { type: Boolean, default: true },
  readonly: { type: Boolean, default: false },
  showStatus: { type: Boolean, default: false },
})

// core API form that current backend expects (as per existing MsForm behavior)
const form = reactive({
  SalaryCompositionCode: '',
  SalaryCompositionName: '',
  SalaryCompositionNature: null,
  SalaryCompositionType: null,
  SalaryCompositionValueType: null,
  SalaryCompositionDescription: '',
  salaryCompositionIsActive: true,
  // 0: Mặc định, 1: Tự thêm (default for new manual items)
  salaryCompositionSource: 1,
  // Thu nhập: dùng natureTaxType (1,2,3). Khấu trừ: dùng natureIsTaxDeducted (boolean)
  natureTaxType: '1',
  natureIsTaxDeducted: false,
})

// validation state
const errors = reactive({ name: '', code: '', type: '', nature: '' })

// UI-only fields (kept locally for UX; not posted by current MsForm behavior)
const unit = ref(null)
const units = ref([
  { id: 1, name: 'Misa Test pdthien 2024' },
  { id: 2, name: 'Đơn vị A' },
  { id: 3, name: 'Đơn vị B' },
])
const organizations = ref([
  { id: 1, name: 'Misa Test pdthien 2024' },
  { id: 2, name: 'Đơn vị A' },
  { id: 3, name: 'Đơn vị B' },
])
const typeOptions = ref([
  { value: 1, name: 'Thông tin nhân viên' },
  { value: 2, name: 'Chấm công' },
  { value: 3, name: 'Doanh số' },
  { value: 4, name: 'KPI' },
  { value: 5, name: 'Sản phẩm' },
  { value: 6, name: 'Lương' },
  { value: 7, name: 'Thuế TNCN' },
  { value: 8, name: 'Bảo hiểm - Công đoàn' },
  { value: 9, name: 'Khác' },
])
const natureOptions = ref([
  { value: 1, name: 'Thu nhập' },
  { value: 2, name: 'Khấu trừ' },
  { value: 3, name: 'Khác' },
])
const valueTypes = ref([
  { id: 1, name: 'Tiền tệ' },
  { id: 2, name: 'Số' },
  { id: 3, name: 'Phần trăm' },
  { id: 4, name: 'Chữ' },
  { id: 5, name: 'Ngày' },
])
const valueScopes = ref([
  { id: 1, name: 'Trong cùng đơn vị công tác' },
  { id: 2, name: 'Dưới quyền' },
  { id: 3, name: 'Thuộc cơ cấu tổ chức' },
])
// value sources loaded from API
const valueSources = ref([])

const taxNature = ref(1)
const quota = ref('')
const allowExceed = ref(false)
const valueType = ref(null)
const valueMode = ref('formula')
const valueScope = ref(null)
const formula = ref('')
const description = ref('')
const showOnPayslip = ref('yes')
const toastRef = ref(null)
const codeEditedByUser = ref(false)

// display-only labels for readonly mode
const display = reactive({
  unitName: '',
  typeName: '',
  valueModeLabel: '',
  structureTypeName: '',
  valueSourceName: '',
})

const typeDict = {
  0: 'Thông tin nhân viên',
  1: 'Chấm công',
  2: 'Doanh số',
  3: 'KPI',
  4: 'Sản phẩm',
  5: 'Lương',
  6: 'Thuế TNCN',
  7: 'Bảo hiểm - Công đoàn',
  8: 'Khác',
}
const structureTypeDict = {
  1: 'Trong cùng đơn vị công tác',
  2: 'Dưới quyền',
  3: 'Thuộc cơ cấu tổ chức',
}
const sourceLabels = { 0: 'Mặc định', 1: 'Tự thêm' }
function dictLabel(dict, v) {
  if (v === undefined || v === null || v === '') return ''
  const n = Number(v)
  return Object.prototype.hasOwnProperty.call(dict, n) ? dict[n] : ''
}
function resolveTypeName(v) {
  return dictLabel(typeDict, v)
}

const firstInputRef = ref(null)

// Helpers for value source display
function valueSourceNameById(id) {
  const o = valueSources.value?.find((x) => x.id === id)
  return o ? o.name : ''
}

function sourceLabel(v) {
  if (v === undefined || v === null || v === '') return ''
  const n = Number(v)
  return Object.prototype.hasOwnProperty.call(sourceLabels, n) ? sourceLabels[n] : ''
}

async function submit() {
  // Validate required fields
  errors.name = form.SalaryCompositionName?.trim() ? '' : 'Không được để trống'
  errors.code = form.SalaryCompositionCode?.trim() ? '' : 'Không được để trống'
  errors.type =
      form.SalaryCompositionType !== null &&
      form.SalaryCompositionType !== undefined &&
      form.SalaryCompositionType !== ''
        ? ''
        : 'Không được để trống'
  errors.nature =
    form.SalaryCompositionNature !== null &&
    form.SalaryCompositionNature !== undefined &&
    form.SalaryCompositionNature !== ''
      ? ''
      : 'Không được để trống'

  //Hàm kiểm tra nếu có lỗi thì không cho submit
  const hasError = Object.values(errors).some(Boolean)
  //Hàm dừng nếu có lỗi
  if (hasError) return false

  // Trả về kết quả
  try {
    await createSalaryComposition(form)
    // Toast success
    const payload = { type: 'success', message: 'Thêm thành công' }
    // local toast (visible if component stays mounted)
    toastRef.value?.show(payload)
    // global toast (persists across route change)
    window.dispatchEvent(new CustomEvent('ms-toast', { detail: payload }))
  } catch (e) {
    // Log detailed backend error for debugging
    console.error('Thêm thất bại:', e?.response?.data || e)
    // Prefer backend-provided message (devMsg), fall back to userMsg, then generic
    const apiMsg = e?.response?.data?.devMsg || e?.response?.data?.userMsg
    const message = apiMsg || 'Thêm thất bại'
    const payload = { type: 'error', message }
    toastRef.value?.show(payload)
    window.dispatchEvent(new CustomEvent('ms-toast', { detail: payload }))
    // Optionally mark the code field error if duplicate code scenario is detected
    if (typeof message === 'string' && message.includes('Mã thành phần đã tồn tại')) {
      errors.code = message
    }
    throw e
  }

  // Đặt lại biểu mẫu sau khi thành công
  resetForm()
  // default trạng thái đang theo dõi cho bản ghi mới
  form.salaryCompositionIsActive = true

  return true
}
function resetForm() {
  form.SalaryCompositionCode = ''
  form.SalaryCompositionName = ''
  form.SalaryCompositionNature = ''
  form.SalaryCompositionType = ''
  form.SalaryCompositionValueType = null
  form.SalaryCompositionDescription = ''
  unit.value = null
  taxNature.value = 1
  quota.value = ''
  allowExceed.value = false
  valueType.value = null
  valueMode.value = 'formula'
  valueScope.value = null
  formula.value = ''
  description.value = ''
  showOnPayslip.value = 'yes'
  codeEditedByUser.value = false
}

//Hàm xử lý khi nhập liệu
function generateCodeFromName(name) {
  if (!name) return ''
  const withoutAccents = name.normalize('NFD').replace(/[\u0300-\u036f]/g, '') // xóa dấu phụ
  let s = withoutAccents
    .replace(/[^A-Za-z0-9]+/g, '_') // không phải chữ cái để gạch dưới
    .replace(/^_+|_+$/g, '') // cắt bớt dấu gạch dưới ở đầu/cuối
    .replace(/_+/g, '_') // thu gọn nhiều dấu gạch dưới
    .toUpperCase()
  return s
}

function onInput(field) {
  if (field === 'name') {
    if (form.SalaryCompositionName?.trim()) errors.name = ''
    // Tự động tạo mã khi người dùng chưa chỉnh sửa mã theo cách thủ công
    if (!codeEditedByUser.value) {
      form.SalaryCompositionCode = generateCodeFromName(form.SalaryCompositionName)
    }
  }
  if (field === 'code') {
    codeEditedByUser.value = true
    if (form.SalaryCompositionCode?.trim()) errors.code = ''
  }
}

function onSelect(field) {
  if (
    field === 'type' &&
    form.SalaryCompositionType !== null &&
    form.SalaryCompositionType !== undefined
  )
    errors.type = ''
  if (
    field === 'nature' &&
    form.SalaryCompositionNature !== null &&
    form.SalaryCompositionNature !== undefined
  )
    errors.nature = ''

  // Chuẩn hóa các trường phụ thuộc khi chuyển đổi bản chất
  if (field === 'nature') {
    const n = Number(form.SalaryCompositionNature)
    if (n === 1) {
      // Thu nhập: đảm bảo radio có giá trị mặc định
      if (!form.natureTaxType) form.natureTaxType = '1'
    } else if (n === 2) {
      // Khấu trừ: radios không áp dụng, chỉ giữ checkbox
      form.natureIsTaxDeducted = !!form.natureIsTaxDeducted
    } else if (n === 3) {
      // Khác: xóa cả hai để tránh trạng thái cũ
      form.natureIsTaxDeducted = false
    }
  }
}

// Hiển thị submit để lớp cha (EditSalary) có thể kích hoạt lưu từ nút header của nó
function focusFirst() {
  // Focus underlying input element of PrimeVue InputText
  nextTick(() => {
    const el = firstInputRef.value?.$el?.querySelector('input') || firstInputRef.value?.$el
    el && el.focus && el.focus()
  })
}

onMounted(() => {
  if (props.autoFocus) {
    focusFirst()
  }
  // Load value sources for the Select
  ;(async () => {
    try {
      const list = await getValueSources()
      valueSources.value = list
      // If prefilled selection exists but not in list, prepend it
      if (form.valueSourceId != null) {
        const exists = valueSources.value.some((v) => v.id === form.valueSourceId)
        if (!exists && display.valueSourceName) {
          valueSources.value = [
            { id: form.valueSourceId, name: display.valueSourceName, code: '' },
            ...valueSources.value,
          ]
        }
      }
    } catch (e) {
      console.error('Failed to load value sources:', e)
    }
  })()
})

function setValues(data) {
  if (!data) return
  // Ánh xạ API camelCase hoặc các trường cùng trường hợp vào các khóa mong đợi của MsForm
  const pick = (a, b) => (a !== undefined && a !== null ? a : b)
  form.SalaryCompositionCode = pick(data.SalaryCompositionCode, data.salaryCompositionCode)
  form.SalaryCompositionName = pick(data.SalaryCompositionName, data.salaryCompositionName)

  // Bản chất: API có thể là 0..2; Tùy chọn MsForm mong đợi là 1..3
  const natureRaw = pick(data.SalaryCompositionNature, data.salaryCompositionNature)
  form.SalaryCompositionNature =
    natureRaw == null ? null : Number(natureRaw) + (Number(natureRaw) <= 3 ? 1 : 0)

  // Kiểu: backend có thể là 0..n; tùy chọn chỉnh sửa sử dụng 1..3. 
  // Giữ nguyên để chỉnh sửa; tính toán tên hiển thị cho mục đích chỉ đọc.
  const typeRaw = pick(data.SalaryCompositionType, data.salaryCompositionType)
  form.SalaryCompositionType = typeRaw
  display.typeName =
    pick(data.SalaryCompositionTypeName, data.salaryCompositionTypeName) ||
    dictLabel(typeDict, typeRaw)

  // ValueType: API có thể là 0..4; Tùy chọn MsForm mong đợi là 1..5
  const vtRaw = pick(data.SalaryCompositionValueType, data.salaryCompositionValueType)
  form.SalaryCompositionValueType =
    vtRaw == null ? null : Number(vtRaw) >= 0 && Number(vtRaw) <= 4 ? Number(vtRaw) + 1 : vtRaw

  form.SalaryCompositionDescription = pick(
    data.SalaryCompositionDescription,
    data.salaryCompositionDescription,
  )

  // Các trường mở rộng tùy chọn được sử dụng trong giao diện người dùng biểu mẫu
  form.salaryCompositionStandard = pick(
    data.salaryCompositionStandard,
    data.SalaryCompositionStandard,
  )
  form.salaryCompositionIsStandard = pick(
    data.salaryCompositionIsStandard,
    data.SalaryCompositionIsStandard,
  )

  // Chế độ giá trị và các tham số liên quan
  const formulaText = pick(data.valueFormula, data.ValueFormula)
  form.valueFormula = formulaText
  // Chế độ suy ra: nếu có công thức, giả sử là 'công thức', nếu không thì là 'tự động tính tổng'
  form.salaryCompositionValue = formulaText && String(formulaText).trim() ? 'formula' : 'autoSum'
  form.structureType = pick(data.structureType, data.StructureType)
  form.valueSourceId = pick(data.valueSourceId, data.ValueSourceId)
  display.structureTypeName = dictLabel(structureTypeDict, form.structureType)
  display.valueSourceName = pick(data.valueSourceName, data.ValueSourceName) || ''
  display.valueModeLabel =
    form.salaryCompositionValue === 'formula'
      ? 'Tính theo công thức tự đặt'
      : 'Tự động cộng tổng giá trị của các nhân viên'

  // Payslip display: API likely 0/1/2 -> yes/no/nonzero
  const payslipRaw = pick(
    data.salaryCompositionDisplayPayslip,
    data.SalaryCompositionDisplayPayslip,
  )
  form.salaryCompositionDisplayPayslip =
    payslipRaw === 1 || payslipRaw === '1'
      ? 'yes'
      : payslipRaw === 0 || payslipRaw === '0'
        ? 'no'
        : payslipRaw === 2 || payslipRaw === '2'
          ? 'nonzero'
          : form.salaryCompositionDisplayPayslip

  // Loại thuế: API 0..2 -> Các radio MsForm mong đợi '1' | '2' | '3'
  const taxRaw = pick(data.natureTaxType, data.NatureTaxType)
  form.natureTaxType =
    taxRaw === undefined || taxRaw === null ? form.natureTaxType : String(Number(taxRaw) + 1)

  // Tên hiển thị của Đơn vị/Tổ chức (chỉ đọc do chưa có chọn tổ chức trong biểu mẫu này)
  display.unitName =
    pick(data.organizationName, data.OrganizationName) || pick(data.unitName, data.UnitName) || ''

  // Đơn vị map chọn giá trị theo tên; nếu không tìm thấy trong danh sách, hãy đưa nó vào để hiển thị
  const uName = display.unitName
  if (uName) {
    let found = units.value.find((u) => u.name === uName)
    if (!found) {
      found = { id: -1, name: uName }
      units.value = [found, ...units.value]
    }
    unit.value = found
  }

  // Đảm bảo Type select hiển thị tùy chọn chính xác: nếu API cung cấp tên loại không có trong typeOptions, hãy thêm nó
  if (
    display.typeName &&
    form.SalaryCompositionType !== null &&
    form.SalaryCompositionType !== undefined
  ) {
    const existing = typeOptions.value.find((o) => o.value === form.SalaryCompositionType)
    if (!existing) {
      typeOptions.value = [
        { value: form.SalaryCompositionType, name: display.typeName },
        ...typeOptions.value,
      ]
    }
  }

  // Đảm bảo lựa chọn Nguồn giá trị hiển thị tùy chọn do API cung cấp
  if (form.valueSourceId != null) {
    const vsExisting = valueSources.value.find((v) => v.id === form.valueSourceId)
    if (!vsExisting && display.valueSourceName) {
      valueSources.value = [
        { id: form.valueSourceId, name: display.valueSourceName },
        ...valueSources.value,
      ]
    }
  }

  // Active status
  const activeRaw = pick(data.salaryCompositionIsActive, data.SalaryCompositionIsActive)
  form.salaryCompositionIsActive =
    activeRaw === undefined || activeRaw === null
      ? form.salaryCompositionIsActive
      : Boolean(activeRaw)

  // Source mapping: 0 -> Mặc định, 1 -> Tự thêm
  const sourceRaw = pick(data.salaryCompositionSource, data.SalaryCompositionSource)
  if (sourceRaw !== undefined && sourceRaw !== null && sourceRaw !== '') {
    const num = Number(sourceRaw)
    if (!Number.isNaN(num)) form.salaryCompositionSource = num
  }
}

// Lấy giá trị biểu mẫu hiện tại để gửi đi
function getValues() {
  // Trả về bản sao của đối tượng biểu mẫu để tránh tham chiếu bên ngoài
  return { ...form }
}
function validate() {
  errors.name = form.SalaryCompositionName?.trim() ? '' : 'Không được để trống'
  errors.code = form.SalaryCompositionCode?.trim() ? '' : 'Không được để trống'
  errors.type =
    form.SalaryCompositionType !== null &&
    form.SalaryCompositionType !== undefined &&
    form.SalaryCompositionType !== ''
      ? ''
      : 'Không được để trống'
  errors.nature =
    form.SalaryCompositionNature !== null &&
    form.SalaryCompositionNature !== undefined &&
    form.SalaryCompositionNature !== ''
      ? ''
      : 'Không được để trống'
  const hasError = Object.values(errors).some(Boolean)
  return !hasError
}

defineExpose({ submit, focusFirst, setValues, getValues, validate })
</script>
<style scoped>
.form-wrap {
  padding: 40px;
  background: #fff;
  border-radius: 8px;
}
.form-row {
  /* Chuyển sang lưới để kiểm soát bố cục nhãn/đầu vào một cách đáp ứng */
  display: grid;
  grid-template-columns: 186px 1fr;
  align-items: center;
  margin-bottom: 16px;
  gap: 12px;
}
.form-label {
  width: 186px;
  font-weight: 600;
}
.required {
  color: #e53935;
}
.input-text {
  width: min(100%, 676px);
  height: 36px;
  font-size: 14px;
}
.input-select {
  width: min(100%, 237px);
  height: 36px;
}
/* Ensure PrimeVue Select text size is 14px inside MsForm */
:deep(.input-select .p-select-label),
:deep(.input-select .p-dropdown-label),
:deep(.input-select [data-pc-section='label']) {
  font-size: 14px !important;
}
/* Also match option items in the panel */
:deep(.input-select .p-select-list .p-select-option),
:deep(.input-select .p-dropdown-items .p-dropdown-item) {
  font-size: 14px !important;
}
/* Style cho văn bản chỉ đọc */
.readonly-text {
  line-height: 36px;
  display: inline-block;
}
/* When a row places controls directly (no wrapper div), keep the same 80% rule */

.w-80 {
  width: min(100%, 676px);
}
.w-200 {
  width: min(100%, 200px);
}
.w-260 {
  width: min(100%, 260px);
}
.gap-8 {
  gap: 8px;
}
.nature-group {
  gap: 16px;
}
/* Ensure the select wrapper inside nature-group doesn't consume full width */
.nature-group {
  /* override .input-text fixed height from reused class */
  height: auto;
}
.nature-group > .input-text1 {
  width: auto;
  flex: 0 0 auto;
}
/* Keep radios right next to the select */
.nature-radios {
  flex: 0 0 auto;
}
.nature-deduct {
  flex: 0 0 auto;
}
.value-block .value-line {
  gap: 10px;
  margin-bottom: 8px;
}
.muted {
  color: #6b7280;
}
.ml-12 {
  margin-left: 12px;
}
.mt-8 {
  margin-top: 8px;
}
.code-block {
  background: #f5f5f5;
  border: 1px solid #e5e7eb;
  border-radius: 4px;
  padding: 8px;
  white-space: pre-wrap;
}
.info-icon {
  margin-left: 8px;
  color: #6b7280;
  border: 1px solid #d9d9d9;
  border-radius: 50%;
  width: 18px;
  height: 18px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 12px;
}
.error-text {
  color: #e53935;
  font-size: 12px;
  margin-top: 4px;
}
/* spacing between custom radios */
.nature-radios :deep(.ms-radio) + :deep(.ms-radio) {
  margin-left: 16px;
}
.payslip-group :deep(.ms-radio) + :deep(.ms-radio) {
  margin-left: 16px;
}

/* PrimeVue checkbox size override no longer needed here after switching to MsCheckbox */

.lblNature {
  margin-left: 8px;
}

/* Desktop: Ensure Tính chất Select width equals Loại thành phần Select */
@media (min-width: 1025px) {
  .nature-group .input-select {
    width: 237px;
    max-width: 237px;
  }
}

/* Responsive: xếp chồng nhãn phía trên đầu vào trên màn hình hẹp hơn */
@media (max-width: 1024px) {
  .form-wrap {
    padding: 24px;
  }
  .form-row {
    grid-template-columns: 1fr;
    align-items: start;
  }
  .form-label {
    width: auto;
    margin-bottom: 4px;
    line-height: 1.3;
  }
  .readonly-text {
    display: block;
    line-height: 1.6;
  }
  .input-text,
  .input-select,
  .w-80,
  .w-200,
  .w-260,
  .input-text1 {
    width: 100% !important;
  }
  /* Allow groups to wrap nicely */
  .nature-group,
  .payslip-group,
  .value-block .value-line {
    flex-wrap: wrap;
    gap: 8px;
  }
  /* For Tính chất: giữ select + radios trên một dòng, cho phép cuộn ngang nếu tràn */
  .nature-group {
    flex-wrap: nowrap;
    overflow-x: auto;
    -webkit-overflow-scrolling: touch;
  }
  /* Remove left margin spacing on stacked lines */
  .ml-12 {
    margin-left: 0;
  }
  /* Any inline width (e.g., 600px) on selects should collapse to full width on mobile */
  .value-block :deep(.p-dropdown),
  .value-block .input-select {
    width: 100% !important;
  }
}

/* MsTree ở mục "Đơn vị áp dụng" có kích thước giống Select và responsive */
.ms-tree-form {
  width: min(100%, 676px);
  height: 36px;
  line-height: 36px;
}
:deep(.ms-tree-form .dx-dropdowneditor-input-wrapper),
:deep(.ms-tree-form .dx-texteditor-input-container),
:deep(.ms-tree-form .dx-texteditor),
:deep(.ms-tree-form .dx-texteditor-input) {
  min-height: 36px;
  height: 36px;
  line-height: 36px;
  padding-top: 0;
  padding-bottom: 0;
}
:deep(.ms-tree-form .dx-texteditor-input-container) {
  display: flex !important; /* override any global hidden state */
  align-items: center;
  gap: 6px; /* space between chips */
  padding: 0 6px; /* small horizontal padding */
  overflow: hidden; /* prevent spill */
}
:deep(.ms-tree-form .placeholder) {
  line-height: 36px; 
}
:deep(.ms-tree-form .dx-dropdowneditor-button) {
  height: 36px;
  line-height: 36px;
}

/* In the MsTree field template, hide the auxiliary DxTextBox so labels start from the left */
:deep(.ms-tree-form .custom-item .dx-texteditor) {
  display: none !important;
}
/* Ensure label container aligns to the left and stays compact */
:deep(.ms-tree-form .custom-item) {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  flex-wrap: nowrap;
}
:deep(.ms-tree-form .custom-item-label) {
  margin: 0;
  padding: 2px 8px;
  background-color: #F2F2F2;
  border-radius: 4px;
  white-space: nowrap;
}

/* Extra-compact on very small screens */
@media (max-width: 640px) {
  .form-wrap {
    padding: 16px;
  }
}
</style>
