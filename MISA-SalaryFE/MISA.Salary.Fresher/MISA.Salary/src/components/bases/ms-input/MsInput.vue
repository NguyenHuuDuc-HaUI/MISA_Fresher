<template>
    <input 
    :type="type"
    :id="id"
    :name="id"
    :class="class"
    :placeholder="placeholder"
    :value="modelValue" />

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
	padding: 0px 12px;
	border-radius: 4px;
	border: 1px solid #E6E6E6;
    /* margin-top: 8px; */
}
input::placeholder{
	color: #9E9E9E;
  	font-size: 14px;
}
input:hover{
	background-color: #E6E6E6;
  	cursor: text;
}
input:focus{
	border: 1px solid #EAF7EE;
  	outline: none;
}
</style>