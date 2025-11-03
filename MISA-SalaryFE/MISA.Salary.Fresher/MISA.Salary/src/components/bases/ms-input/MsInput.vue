<template>
    <input 
    :type="type"
    :id="id"
    :name="id"
    :class="class"
    :placeholder="placeholder"
    :value="modelValue"
    @input="$emit('update:modelValue', $event.target.value)" />

</template>
<script setup>
import { defineProps, defineEmits } from 'vue'
const props = defineProps({
    type: {
        type: String,
        default: 'text'
    },
    id: {
        type: String,
        default: ''
    },
    class: {
        type: String,
        default: 'form-input'
    },
    placeholder: {
        type: String,
        default: ''
    },
    modelValue: {
        type: [String, Number],
        default: ''
    }
})
const emit = defineEmits(['update:modelValue'])

</script>
<style scoped>
input{
	height: 36px;
	padding: 0px 20px;
	border-radius: 4px;
	border: 1px solid #E0E0E0;
    /* margin-top: 8px; */
}
input::placeholder{
	color: #9E9E9E;
  	font-size: 14px;
}
input:hover{
  	cursor: text;
    border-color: #34B057;
}
input:focus{
  	outline: none;
    border-color: #34B057;
}
</style>