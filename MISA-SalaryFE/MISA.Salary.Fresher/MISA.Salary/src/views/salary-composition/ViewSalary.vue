<template>
	<div class="view-salary d-flex flex-direction-column">
			<HeaderMain
				:title="headerTitle"
				:showBack="true"
				:actions="headerActions"
				:split="splitConfig"
				@back="onBack"
				@action="onHeaderAction"
				@split-click="onSplitMain"
				@split-select="onSplitSelect"
			/>

			<div class="content-card" :class="{ 'view-only': isViewOnly }">
			<!-- Reuse MsForm to render fields; interactions disabled via CSS below -->
			<MsForm ref="msFormRef" :autoFocus="false" :showStatus="true" />
		</div>
			<!-- Delete confirmation modal -->
			<MsModal
				:show="confirmDeleteVisible"
				title="Thông báo"
				width="520px"
				@close="cancelDelete"
			>
				<template #body>
					<p>
						Bạn có chắc chắn muốn xóa thành phần lương
						<strong>{{ detail?.salaryCompositionName }}</strong>
						không?
					</p>
				</template>
				<template #footer>
					<MsButton class="btn-white" @click="cancelDelete">Hủy</MsButton>
					<MsButton class="btn-danger" style="margin-left: 8px" @click="confirmDelete">Xóa</MsButton>
				</template>
			</MsModal>
	</div>
</template>

<script setup>
	import { ref, computed, onMounted, watch, nextTick } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import HeaderMain from './HeaderMain.vue'
	import { getSalaryCompositionById, deleteSalaryCompositionById } from '@/assets/js/services/salaryCompositionService.js'
import MsForm from '@/components/bases/ms-form/MsForm.vue'
	import MsModal from '@/components/bases/ms-modal/MsModal.vue'
	import MsButton from '@/components/bases/ms-button/MsButton.vue'

const route = useRoute()
const router = useRouter()
const id = computed(() => route.params.id)

const detail = ref({})
const loading = ref(false)
const error = ref('')

const headerTitle = computed(() => detail.value?.salaryCompositionName || 'Xem thành phần lương')
const headerActions = [
	{ key: 'edit', label: 'Sửa', curClass: 'btn-success' },
]
const splitConfig = {
	label: ' ',
	curClass: 'btn-white',
	icon: 'icon-three-dots',
	primaryToggles: true,
	hideToggle: true,
	items: [
		{ label: 'Nhân bản', value: 'clone', icon: 'icon-clone' },
		{ label: 'Xóa', value: 'delete', icon: 'icon-delete', variant: 'danger' },
	],
}

function onBack() {
	router.back()
}

function display(v) {
	return v === null || v === undefined ? '' : v
}
function formatDate(val) {
	if (!val) return ''
	const d = new Date(val)
	return isNaN(d.getTime()) ? '' : d.toLocaleDateString('vi-VN')
}

const payslipVal = computed(() => {
	const v = detail.value?.salaryCompositionDisplayPayslip
	if (v === 0 || v === 1 || v === 2) return v
	return 1
})
const activeVal = computed(() => {
	const v = detail.value?.salaryCompositionIsActive
	return !!v
})

const msFormRef = ref(null)
const isViewOnly = ref(true)
const confirmDeleteVisible = ref(false)

async function fetchDetail() {
	if (!id.value) return
	try {
		loading.value = true
		const res = await getSalaryCompositionById(id.value)
		detail.value = res?.data || {}
		// Populate MsForm with fetched data
		nextTick(() => {
			msFormRef.value?.setValues?.(detail.value)
		})
	} catch (e) {
		error.value = e?.message || 'Không xác định'
	} finally {
		loading.value = false
	}
}

onMounted(fetchDetail)
watch(id, fetchDetail)

function onHeaderAction(btn) {
	if (btn?.key === 'edit') {
		// enable editing by removing view-only interaction lock
		isViewOnly.value = false
		// focus first input for convenience
		nextTick(() => msFormRef.value?.focusFirst?.())
	}
}

function onSplitMain() {
	// no-op for now
}
function onSplitSelect(item) {
	if (!item) return
	if (item.value === 'clone') {
		// Navigate to new form for cloning; future: pass state/prefill
		router.push({ name: 'EditSalary' })
	}
	if (item.value === 'delete') {
		confirmDeleteVisible.value = true
	}
}

function cancelDelete() { confirmDeleteVisible.value = false }
async function confirmDelete() {
	if (!id.value) return
	try {
		await deleteSalaryCompositionById(id.value)
		router.push({ name: 'MainSalary' })
	} catch (e) {
		console.error('Xóa thất bại:', e)
	} finally {
		confirmDeleteVisible.value = false
	}
}
</script>

<style scoped>
.view-salary {
	padding: 16px 24px;
	background-color: #f2f2f2;
	display: flex;
	flex-direction: column;
	height: 100%;
	flex: 1 1 auto;
	min-height: 0; /* allow inner container to scroll */
}
.content-card {
	background: #fff;
	padding: 16px 20px;
	border-radius: 4px;
	position: relative;
	/* make the content area scroll vertically when overflowing */
	flex: 1 1 auto;
	min-height: 0;
	overflow-y: auto;
	overflow-x: hidden;
}
/* Disable interactions for inputs only (keep container scrollable) when in view-only mode */
.view-only :deep(.form-wrap .p-inputtext,
			.form-wrap .p-inputtextarea,
			.form-wrap .p-dropdown,
			.form-wrap .p-radiobutton,
			.form-wrap .p-checkbox,
			.form-wrap input,
			.form-wrap textarea,
			.form-wrap select,
			.form-wrap button,
			/* custom radio component */
			.form-wrap .ms-radio,
			.form-wrap .ms-radio__label,
			.form-wrap .ms-radio__input,
			/* other PrimeVue inputs if present */
			.form-wrap .p-multiselect,
			.form-wrap .p-calendar,
			.form-wrap .p-inputnumber) {
	pointer-events: none;
}

/* Final safeguard in view-only mode: disable entire form area interactions (scrolling stays on parent) */
.view-only :deep(.form-wrap) { pointer-events: none; }
</style>