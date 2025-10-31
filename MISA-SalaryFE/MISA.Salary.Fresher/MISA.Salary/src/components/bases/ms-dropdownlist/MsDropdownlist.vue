<template>
  <div class="base-dropdown d-flex flex-direction-column">
    <!-- Nhãn -->
    <label v-if="label" :for="id" class="dropdown-label">
      {{ label }}
      <span v-if="required" class="required">*</span>
    </label>

    <!-- Dropdown chính -->
    <select
      :id="id"
      :name="name || id"
      :value="modelValue"
      :disabled="disabled"
      class="dropdown-select"
      @change="onChange"
    >
      <!-- Option placeholder -->
      <option v-if="placeholder" value="" disabled hidden>
        {{ placeholder }}
      </option>

      <!-- Danh sách options -->
      <option v-for="opt in options" :key="String(opt?.value ?? '')" :value="opt?.value ?? ''">
        {{ opt?.text ?? '' }}
      </option>
    </select>
  </div>
</template>

<script setup>
import { defineProps, defineEmits } from 'vue'

const props = defineProps({
  id: { type: String, default: '' },
  name: { type: String, default: '' },
  label: { type: String, default: '' },
  placeholder: { type: String, default: '' },
  options: { type: Array, default: () => [] }, // [{value, text}]
  modelValue: { type: [String, Number, null], default: '' },
  disabled: { type: Boolean, default: false },
  required: { type: Boolean, default: false },
})

const emit = defineEmits(['update:modelValue', 'change'])

function onChange(e) {
  const val = e?.target?.value
  emit('update:modelValue', val)
  emit('change', val)
}
</script>

<style scoped>
.base-dropdown {
  gap: 4px;
}

/* Label */
.dropdown-label {
  font-size: 14px;
  color: #212121;
}

.required {
  color: red;
  margin-left: 4px;
}

/* Select chính */
.dropdown-select {
  width: 160px;
  height: 36px;
  padding: 8px 8px;
  border-radius: 4px;
  cursor: pointer;
  background-color: #ffffff;
  font-size: 14px;
  color: #212121;
}

/* Khi focus (bôi viền xanh) */
.dropdown-select:focus {
  outline: none;
  border-color: #2ecc71;
  box-shadow: 0 0 0 2px #dcf1d8;
}
</style>
