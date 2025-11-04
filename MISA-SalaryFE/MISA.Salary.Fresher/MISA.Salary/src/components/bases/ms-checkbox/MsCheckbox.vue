<template>
  <label
    class="ms-checkbox"
    :class="{ 'is-disabled': disabled, 'is-checked': isChecked, 'is-indeterminate': indeterminate }"
    :style="rootStyle"
  >
    <input
      ref="inputEl"
      type="checkbox"
      :id="inputId"
      :name="name"
      :checked="isChecked"
      :disabled="disabled"
      :aria-checked="indeterminate ? 'mixed' : isChecked ? 'true' : 'false'"
      @change="onChange"
      @keydown.space.prevent="toggle"
      @keydown.enter.prevent="toggle"
    />
    <span class="box" aria-hidden="true"></span>
    <span v-if="$slots.default || label" class="label-text"><slot>{{ label }}</slot></span>
  </label>
</template>

<script setup>
import { computed, ref, watch, onMounted } from 'vue'

const props = defineProps({
  modelValue: { type: [Boolean, Array, String, Number, Object], default: false },
  value: { type: [String, Number, Boolean, Object], default: true },
  trueValue: { type: [String, Number, Boolean, Object], default: true },
  falseValue: { type: [String, Number, Boolean, Object], default: false },
  id: { type: String, default: '' },
  name: { type: String, default: '' },
  label: { type: String, default: '' },
  disabled: { type: Boolean, default: false },
  indeterminate: { type: Boolean, default: false },
  size: { type: Number, default: 16 },
})

const emit = defineEmits(['update:modelValue', 'change'])

const uid = `ms-chk-${Math.random().toString(36).slice(2, 9)}`
const inputId = computed(() => props.id || uid)

const isArrayModel = computed(() => Array.isArray(props.modelValue))

const isChecked = computed(() => {
  if (isArrayModel.value) {
    const arr = props.modelValue || []
    return arr.some((v) => v === props.value)
  }
  return props.modelValue === props.trueValue || props.modelValue === true
})

function updateIndeterminate() {
  if (inputEl.value) {
    inputEl.value.indeterminate = !!props.indeterminate
  }
}

const inputEl = ref(null)

onMounted(updateIndeterminate)
watch(() => props.indeterminate, updateIndeterminate)

function onChange(e) {
  if (props.disabled) return
  const checked = e.target.checked
  if (isArrayModel.value) {
    const current = Array.isArray(props.modelValue) ? [...props.modelValue] : []
    const idx = current.findIndex((v) => v === props.value)
    if (checked && idx === -1) current.push(props.value)
    if (!checked && idx !== -1) current.splice(idx, 1)
    emit('update:modelValue', current)
    emit('change', current)
  } else {
    const newVal = checked ? props.trueValue : props.falseValue
    emit('update:modelValue', newVal)
    emit('change', newVal)
  }
}

function toggle() {
  if (props.disabled) return
  // Synthesize a toggle by inverting current checked state
  const fakeEvent = { target: { checked: !isChecked.value } }
  onChange(fakeEvent)
}

const rootStyle = computed(() => ({ '--ms-checkbox-size': `${props.size}px` }))
</script>

<style scoped>
.ms-checkbox {
  --ms-checkbox-size: 16px;
  display: inline-flex;
  align-items: center;
  cursor: pointer;
  user-select: none;
}
.ms-checkbox.is-disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

/* Visually hidden native input but still focusable */
.ms-checkbox input[type='checkbox'] {
  position: absolute;
  opacity: 0;
  width: 0;
  height: 0;
}

.ms-checkbox .box {
  width: var(--ms-checkbox-size);
  height: var(--ms-checkbox-size);
  border: 1px solid #d1d5db; /* gray-300 */
  background: #fff;
  border-radius: 3px;
  display: inline-block;
  position: relative;
  transition: background-color 0.15s ease, border-color 0.15s ease, box-shadow 0.15s ease;
  flex: 0 0 var(--ms-checkbox-size);
}

/* Focus ring using sibling selector */
.ms-checkbox input[type='checkbox']:focus-visible + .box {
  outline: 2px solid #9cd5b3; /* match success tint */
  outline-offset: 2px;
}

/* Checked state */
.ms-checkbox.is-checked .box {
  background-color: #34b057; /* green */
  border-color: #34b057;
}
.ms-checkbox.is-checked .box::after {
  content: '';
  position: absolute;
  left: 50%;
  top: 50%;
  width: calc(var(--ms-checkbox-size) * 0.45);
  height: calc(var(--ms-checkbox-size) * 0.7);
  border: 2px solid #ffffff; /* tick thickness */
  border-top: 0;
  border-left: 0;
  transform: translate(-50%, -60%) rotate(45deg);
}

/* Indeterminate state */
.ms-checkbox.is-indeterminate .box {
  background-color: #34b057;
  border-color: #34b057;
}
.ms-checkbox.is-indeterminate .box::after {
  content: '';
  position: absolute;
  left: 50%;
  top: 50%;
  width: calc(var(--ms-checkbox-size) * 0.6);
  height: 2px;
  background: #ffffff;
  border-radius: 1px;
  transform: translate(-50%, -50%);
}

.ms-checkbox .label-text {
  margin-left: 8px;
  font-size: 14px;
  color: #111827; /* gray-900 */
}
</style>