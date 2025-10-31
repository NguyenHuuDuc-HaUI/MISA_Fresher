<template>
	<div class="ms-radio" :class="[sizeClass, { 'is-disabled': disabled }]" :style="cssVars">
		<input
			:id="computedId"
			class="ms-radio__input"
			type="radio"
			:name="name"
			:value="value"
			:checked="isChecked"
			:disabled="disabled"
			:aria-checked="isChecked ? 'true' : 'false'"
			:aria-disabled="disabled ? 'true' : 'false'"
			@change="onChange"
			@focus="onFocus"
			@blur="onBlur"
		/>
		<label class="ms-radio__label" :for="computedId">
			<span class="ms-radio__box" aria-hidden="true">
				<span class="ms-radio__dot"></span>
			</span>
			<span v-if="label" class="ms-radio__text">{{ label }}</span>
		</label>
	</div>
  
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
	modelValue: { type: [String, Number, Boolean, Object], default: null },
	value: { type: [String, Number, Boolean, Object], required: true },
	name: { type: String, default: '' },
	label: { type: String, default: '' },
	disabled: { type: Boolean, default: false },
	inputId: { type: String, default: '' },
	color: { type: String, default: '#2CA01C' }, // primary green by default
	size: { type: String, default: 'md' }, // 'sm' | 'md' | 'lg'
})

const emit = defineEmits(['update:modelValue', 'change', 'focus', 'blur'])

const computedId = computed(() => props.inputId || `ms-radio-${Math.random().toString(36).slice(2, 9)}`)

const isChecked = computed(() => {
	// shallow equality is fine for primitives; for objects, compare JSON as a fallback
	if (typeof props.modelValue === 'object' && props.modelValue !== null) {
		try { return JSON.stringify(props.modelValue) === JSON.stringify(props.value) } catch { return false }
	}
	return props.modelValue === props.value
})

const sizeClass = computed(() => ({
	'size-sm': props.size === 'sm',
	'size-md': props.size === 'md',
	'size-lg': props.size === 'lg',
}))

const cssVars = computed(() => ({ '--ms-radio-color': props.color }))

function onChange(e) {
	if (props.disabled) return
	emit('update:modelValue', props.value)
	emit('change', props.value)
}
function onFocus(e) { emit('focus', e) }
function onBlur(e) { emit('blur', e) }
</script>

<style scoped>
.ms-radio {
	--ms-radio-color: #2CA01C;
	--ms-radio-size: 18px; /* default for md */
	--ms-radio-border: #d1d5db;
	--ms-radio-dot-size: 10px;
	display: inline-flex;
	align-items: center;
	gap: 8px;
}
.ms-radio.size-sm { --ms-radio-size: 16px; --ms-radio-dot-size: 8px; }
.ms-radio.size-md { --ms-radio-size: 18px; --ms-radio-dot-size: 10px; }
.ms-radio.size-lg { --ms-radio-size: 20px; --ms-radio-dot-size: 12px; }

.ms-radio__input {
	position: absolute;
	opacity: 0;
	width: 0;
	height: 0;
}

.ms-radio__label {
	display: inline-flex;
	align-items: center;
	cursor: pointer;
	user-select: none;
	gap: 8px;
    margin-right: 32px;
}

.is-disabled .ms-radio__label { cursor: not-allowed; opacity: 0.6; }

.ms-radio__box {
	width: var(--ms-radio-size);
	height: var(--ms-radio-size);
	border: 2px solid var(--ms-radio-border);
	border-radius: 50%;
	display: inline-flex;
	align-items: center;
	justify-content: center;
	transition: border-color .15s ease, box-shadow .15s ease;
}
.ms-radio__dot {
	width: var(--ms-radio-dot-size);
	height: var(--ms-radio-dot-size);
	border-radius: 50%;
	background-color: transparent;
	opacity: 0;
	transition: background-color .15s ease, opacity .15s ease;
}

/* Hover visual */
.ms-radio__label:hover .ms-radio__box {
	border-color: #9ca3af;
}

/* Focus ring using sibling selector */
.ms-radio__input:focus-visible + .ms-radio__label .ms-radio__box {
	box-shadow: 0 0 0 3px rgba(44,160,28,0.12);
}

/* Checked state */
.ms-radio__input:checked + .ms-radio__label .ms-radio__box {
	border-color: var(--ms-radio-color);
	box-shadow: 0 0 0 3px rgba(44,160,28,0.12);
}
.ms-radio__input:checked + .ms-radio__label .ms-radio__box .ms-radio__dot {
	background-color: var(--ms-radio-color);
	opacity: 1;
}

.ms-radio__text { color: #111827; }
</style>